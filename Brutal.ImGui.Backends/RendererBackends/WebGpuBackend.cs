using Brutal.ImGuiApi;
using Brutal.WebGpuApi;

namespace Brutal.ImGuiApi.Backends;

/**
 * Brutal port of imgui_impl_wgpu.cpp (docking branch).
 * Key variations, matching the Vulkan backend:
 * - Instance state instead of process-wide statics.
 * - No multi-context.
 * - Records into a render pass the application already began.
 * - WGSL only. SPIR-V is not portable to browser WebGPU.
 * - RendererHasViewports is set only off the browser. Extra OS windows are not created;
 *   the flag is off unless the host can open them, and this backend still draws the main viewport.
 */
public sealed unsafe class WebGpuBackend : IRendererBackend
{
    public struct CreateInfo
    {
        public required Device Device;
        public required Queue Queue;
        public required WGPUTextureFormat RenderTargetFormat;
        public int FramesInFlight;
    }

    const string VertexWgsl = """
        struct VertexInput {
            @location(0) position: vec2<f32>,
            @location(1) uv: vec2<f32>,
            @location(2) color: vec4<f32>,
        };

        struct VertexOutput {
            @builtin(position) position: vec4<f32>,
            @location(0) color: vec4<f32>,
            @location(1) uv: vec2<f32>,
        };

        struct Uniforms {
            mvp: mat4x4<f32>,
            gamma: f32,
        };

        @group(0) @binding(0) var<uniform> uniforms: Uniforms;

        @vertex
        fn main(in: VertexInput) -> VertexOutput {
            var out: VertexOutput;
            out.position = uniforms.mvp * vec4<f32>(in.position, 0.0, 1.0);
            out.color = in.color;
            out.uv = in.uv;
            return out;
        }
        """;

    const string FragmentWgsl = """
        struct VertexOutput {
            @builtin(position) position: vec4<f32>,
            @location(0) color: vec4<f32>,
            @location(1) uv: vec2<f32>,
        };

        struct Uniforms {
            mvp: mat4x4<f32>,
            gamma: f32,
        };

        @group(0) @binding(0) var<uniform> uniforms: Uniforms;
        @group(0) @binding(1) var s: sampler;
        @group(1) @binding(0) var t: texture_2d<f32>;

        @fragment
        fn main(in: VertexOutput) -> @location(0) vec4<f32> {
            let color = in.color * textureSample(t, s, in.uv);
            let corrected_color = pow(color.rgb, vec3<f32>(uniforms.gamma));
            return vec4<f32>(corrected_color, color.a);
        }
        """;

    readonly Device _device;
    readonly Queue _queue;
    readonly WGPUTextureFormat _format;
    readonly Frame[] _frames;
    readonly Dictionary<ulong, BindGroup> _imageBindGroups = new();
    readonly List<Texture> _textures = new();
    readonly List<TextureView> _textureViews = new();

    ShaderModule? _vertexShader;
    ShaderModule? _fragmentShader;
    BindGroupLayout? _commonLayout;
    BindGroupLayout? _imageLayout;
    PipelineLayout? _pipelineLayout;
    RenderPipeline? _pipeline;
    GpuBuffer? _uniforms;
    Sampler? _samplerLinear;
    Sampler? _samplerNearest;
    BindGroup? _commonLinear;
    BindGroup? _commonNearest;
    int _frameIndex;
    int _vertexStride;

    public WebGpuBackend(in CreateInfo info)
    {
        _device = info.Device;
        _queue = info.Queue;
        _format = info.RenderTargetFormat;
        var frames = info.FramesInFlight < 1 ? 1 : info.FramesInFlight;
        _frames = new Frame[frames];

        var io = ImGui.GetIO();
        io.BackendFlags |= ImGuiBackendFlags.RendererHasVtxOffset | ImGuiBackendFlags.RendererHasTextures;
        if (!OperatingSystem.IsBrowser())
            io.BackendFlags |= ImGuiBackendFlags.RendererHasViewports;

        CreateDeviceObjects();
    }

    public void NewFrame() { }

    public void RenderDrawData(ImDrawData drawData, RenderPassEncoder pass)
    {
        var width = (int)(drawData.DisplaySize.X * drawData.FramebufferScale.X + 0.5f);
        var height = (int)(drawData.DisplaySize.Y * drawData.FramebufferScale.Y + 0.5f);
        if (width <= 0 || height <= 0 || drawData.CmdListCount == 0 || _pipeline is null)
            return;

        for (var i = 0; i < drawData.TextureCount; i++)
        {
            var tex = drawData.GetTexture(i);
            if (tex.Status != ImGuiTextureStatus.Ok)
                UpdateTexture(tex);
        }

        _frameIndex++;
        ref var frame = ref _frames[_frameIndex % _frames.Length];
        UploadGeometry(drawData, ref frame);
        SetupRenderState(drawData, pass, frame, width, height);

        var clipScale = drawData.FramebufferScale;
        var clipOff = drawData.DisplayPos;
        var vtxOffset = 0;
        var idxOffset = 0;
        for (var listIndex = 0; listIndex < drawData.CmdListCount; listIndex++)
        {
            var drawList = drawData.GetCmdList(listIndex);
            for (var cmdIndex = 0; cmdIndex < drawList.CmdCount; cmdIndex++)
            {
                var cmd = drawList.GetCmd(cmdIndex);
                if (cmd.HasUserCallback)
                {
                    if (cmd.IsResetRenderState)
                        SetupRenderState(drawData, pass, frame, width, height);
                    else
                        cmd.InvokeUserCallback();
                    continue;
                }

                if (_imageBindGroups.TryGetValue(cmd.TexID, out var imageGroup))
                    pass.SetBindGroup(1, imageGroup);

                var clipMinX = (cmd.ClipRect.X - clipOff.X) * clipScale.X;
                var clipMinY = (cmd.ClipRect.Y - clipOff.Y) * clipScale.Y;
                var clipMaxX = (cmd.ClipRect.Z - clipOff.X) * clipScale.X;
                var clipMaxY = (cmd.ClipRect.W - clipOff.Y) * clipScale.Y;
                if (clipMinX < 0) clipMinX = 0;
                if (clipMinY < 0) clipMinY = 0;
                if (clipMaxX > width) clipMaxX = width;
                if (clipMaxY > height) clipMaxY = height;
                if (clipMaxX <= clipMinX || clipMaxY <= clipMinY)
                    continue;

                WebGpu.PInvoke.wgpuRenderPassEncoderSetScissorRect(
                    pass.Handle,
                    (uint)clipMinX,
                    (uint)clipMinY,
                    (uint)(clipMaxX - clipMinX),
                    (uint)(clipMaxY - clipMinY)
                );
                WebGpu.PInvoke.wgpuRenderPassEncoderDrawIndexed(
                    pass.Handle,
                    cmd.ElemCount,
                    1,
                    cmd.IdxOffset + (uint)idxOffset,
                    (int)(cmd.VtxOffset + (uint)vtxOffset),
                    0
                );
            }

            idxOffset += drawList.IdxCount;
            vtxOffset += drawList.VtxCount;
        }
    }

    public void Dispose()
    {
        foreach (var group in _imageBindGroups.Values)
            group.Dispose();
        _imageBindGroups.Clear();
        foreach (var view in _textureViews)
            view.Dispose();
        foreach (var texture in _textures)
            texture.Dispose();
        _commonLinear?.Dispose();
        _commonNearest?.Dispose();
        _samplerLinear?.Dispose();
        _samplerNearest?.Dispose();
        _uniforms?.Dispose();
        _pipeline?.Dispose();
        _pipelineLayout?.Dispose();
        _imageLayout?.Dispose();
        _commonLayout?.Dispose();
        _fragmentShader?.Dispose();
        _vertexShader?.Dispose();
        foreach (ref var frame in _frames.AsSpan())
        {
            frame.VertexBuffer?.Dispose();
            frame.IndexBuffer?.Dispose();
        }
    }

    void CreateDeviceObjects()
    {
        _vertexShader = _device.CreateShaderModule(VertexWgsl);
        _fragmentShader = _device.CreateShaderModule(FragmentWgsl);

        var commonEntries = new WGPUBindGroupLayoutEntry[2];
        commonEntries[0] = new WGPUBindGroupLayoutEntry
        {
            Binding = 0,
            Visibility = WGPUShaderStage.Vertex | WGPUShaderStage.Fragment,
            Buffer = new WGPUBufferBindingLayout { Type = WGPUBufferBindingType.Uniform },
        };
        commonEntries[1] = new WGPUBindGroupLayoutEntry
        {
            Binding = 1,
            Visibility = WGPUShaderStage.Fragment,
            Sampler = new WGPUSamplerBindingLayout { Type = WGPUSamplerBindingType.Filtering },
        };
        var imageEntry = new WGPUBindGroupLayoutEntry
        {
            Binding = 0,
            Visibility = WGPUShaderStage.Fragment,
            Texture = new WGPUTextureBindingLayout
            {
                SampleType = WGPUTextureSampleType.Float,
                ViewDimension = WGPUTextureViewDimension._2D,
            },
        };

        fixed (WGPUBindGroupLayoutEntry* commonPtr = commonEntries)
        {
            _commonLayout = _device.CreateBindGroupLayout(
                new WGPUBindGroupLayoutDescriptor { EntryCount = 2, Entries = commonPtr }
            );
            _imageLayout = _device.CreateBindGroupLayout(
                new WGPUBindGroupLayoutDescriptor { EntryCount = 1, Entries = &imageEntry }
            );
        }

        var layouts = stackalloc WGPUBindGroupLayout[2];
        layouts[0] = _commonLayout.Handle;
        layouts[1] = _imageLayout.Handle;
        _pipelineLayout = _device.CreatePipelineLayout(
            new WGPUPipelineLayoutDescriptor { BindGroupLayoutCount = 2, BindGroupLayouts = layouts }
        );

        _vertexStride = ImDrawVert.Size;
        if (_vertexStride < 20 || ImDrawIdx.Size != sizeof(ushort))
            throw new InvalidOperationException(
                $"Unexpected Dear ImGui vertex layout (vert {_vertexStride}, idx {ImDrawIdx.Size}).");

        var attributes = stackalloc WGPUVertexAttribute[3];
        attributes[0] = new WGPUVertexAttribute { Format = WGPUVertexFormat.Float32x2, Offset = 0, ShaderLocation = 0 };
        attributes[1] = new WGPUVertexAttribute { Format = WGPUVertexFormat.Float32x2, Offset = 8, ShaderLocation = 1 };
        attributes[2] = new WGPUVertexAttribute { Format = WGPUVertexFormat.Unorm8x4, Offset = 16, ShaderLocation = 2 };
        var bufferLayout = new WGPUVertexBufferLayout
        {
            ArrayStride = (ulong)_vertexStride,
            StepMode = WGPUVertexStepMode.Vertex,
            AttributeCount = 3,
            Attributes = attributes,
        };

        using var entry = new Utf8("main");
        var blend = new WGPUBlendState
        {
            Color = new WGPUBlendComponent
            {
                Operation = WGPUBlendOperation.Add,
                SrcFactor = WGPUBlendFactor.SrcAlpha,
                DstFactor = WGPUBlendFactor.OneMinusSrcAlpha,
            },
            Alpha = new WGPUBlendComponent
            {
                Operation = WGPUBlendOperation.Add,
                SrcFactor = WGPUBlendFactor.One,
                DstFactor = WGPUBlendFactor.OneMinusSrcAlpha,
            },
        };
        var target = new WGPUColorTargetState
        {
            Format = _format,
            Blend = &blend,
            WriteMask = WGPUColorWriteMask.All,
        };
        var vertex = new WGPUVertexState
        {
            Module = _vertexShader.Handle,
            EntryPoint = entry.View,
            BufferCount = 1,
            Buffers = &bufferLayout,
        };
        var fragment = new WGPUFragmentState
        {
            Module = _fragmentShader.Handle,
            EntryPoint = entry.View,
            TargetCount = 1,
            Targets = &target,
        };
        var pipeline = new WGPURenderPipelineDescriptor
        {
            Layout = _pipelineLayout.Handle,
            Vertex = vertex,
            Primitive = new WGPUPrimitiveState
            {
                Topology = WGPUPrimitiveTopology.TriangleList,
                FrontFace = WGPUFrontFace.CW,
                CullMode = WGPUCullMode.None,
            },
            Multisample = new WGPUMultisampleState(),
            Fragment = &fragment,
        };
        _pipeline = _device.CreateRenderPipeline(pipeline);

        _uniforms = _device.CreateBuffer(WGPUBufferUsage.CopyDst | WGPUBufferUsage.Uniform, 256);
        _samplerLinear = CreateSampler(WGPUFilterMode.Linear, WGPUMipmapFilterMode.Linear);
        _samplerNearest = CreateSampler(WGPUFilterMode.Nearest, WGPUMipmapFilterMode.Nearest);
        _commonLinear = CreateCommonGroup(_samplerLinear);
        _commonNearest = CreateCommonGroup(_samplerNearest);
    }

    Sampler CreateSampler(WGPUFilterMode filter, WGPUMipmapFilterMode mip)
    {
        return _device.CreateSampler(
            new WGPUSamplerDescriptor
            {
                AddressModeU = WGPUAddressMode.ClampToEdge,
                AddressModeV = WGPUAddressMode.ClampToEdge,
                AddressModeW = WGPUAddressMode.ClampToEdge,
                MagFilter = filter,
                MinFilter = filter,
                MipmapFilter = mip,
                MaxAnisotropy = 1,
            }
        );
    }

    BindGroup CreateCommonGroup(Sampler sampler)
    {
        var entries = stackalloc WGPUBindGroupEntry[2];
        entries[0] = new WGPUBindGroupEntry { Binding = 0, Buffer = _uniforms!.Handle, Size = 80 };
        entries[1] = new WGPUBindGroupEntry { Binding = 1, Sampler = sampler.Handle };
        return _device.CreateBindGroup(
            new WGPUBindGroupDescriptor
            {
                Layout = _commonLayout!.Handle,
                EntryCount = 2,
                Entries = entries,
            }
        );
    }

    void UploadGeometry(ImDrawData drawData, ref Frame frame)
    {
        var vertexBytes = drawData.TotalVtxCount * _vertexStride;
        var indexBytes = drawData.TotalIdxCount * sizeof(ushort);
        // Triangle lists make the index count a multiple of 3, so the byte size can be 2 mod 4.
        // WebGPU createBuffer and writeBuffer both require a multiple of 4. The extra bytes stay zero
        // and are never drawn; DrawIndexed uses ElemCount.
        var indexUpload = (indexBytes + 3) & ~3;
        if (vertexBytes > 0 && (frame.VertexBuffer is null || frame.VertexCapacity < vertexBytes))
        {
            frame.VertexBuffer?.Dispose();
            frame.VertexCapacity = vertexBytes + 5000 * _vertexStride;
            frame.VertexBuffer = _device.CreateBuffer(
                WGPUBufferUsage.CopyDst | WGPUBufferUsage.Vertex,
                (ulong)frame.VertexCapacity
            );
        }

        if (indexUpload > 0 && (frame.IndexBuffer is null || frame.IndexCapacity < indexUpload))
        {
            frame.IndexBuffer?.Dispose();
            frame.IndexCapacity = indexUpload + 10000 * sizeof(ushort);
            frame.IndexBuffer = _device.CreateBuffer(
                WGPUBufferUsage.CopyDst | WGPUBufferUsage.Index,
                (ulong)frame.IndexCapacity
            );
        }

        if (vertexBytes == 0 || frame.VertexBuffer is null || frame.IndexBuffer is null)
            return;

        var vertices = new byte[vertexBytes];
        var indices = new byte[indexUpload];
        fixed (byte* vtxPtr = vertices)
        fixed (byte* idxPtr = indices)
        {
            var vtxDst = vtxPtr;
            var idxDst = (ushort*)idxPtr;
            for (var i = 0; i < drawData.CmdListCount; i++)
            {
                var list = drawData.GetCmdList(i);
                var vtxCount = list.VtxCount;
                var idxCount = list.IdxCount;
                if (vtxCount > 0)
                {
                    var bytes = vtxCount * _vertexStride;
                    Buffer.MemoryCopy((void*)list.VtxBuffer.Data, vtxDst, vertexBytes, bytes);
                    vtxDst += bytes;
                }

                if (idxCount > 0)
                    Buffer.MemoryCopy((void*)list.IdxBuffer.Data, idxDst, indexBytes, idxCount * sizeof(ushort));
                idxDst += idxCount;
            }
        }

        _queue.WriteBuffer(frame.VertexBuffer, 0, vertices);
        if (indexUpload > 0)
            _queue.WriteBuffer(frame.IndexBuffer, 0, indices);
        frame.VertexUploaded = vertexBytes;
        frame.IndexUploaded = indexBytes;
    }

    void SetupRenderState(ImDrawData drawData, RenderPassEncoder pass, Frame frame, int width, int height)
    {
        var left = drawData.DisplayPos.X;
        var right = drawData.DisplayPos.X + drawData.DisplaySize.X;
        var top = drawData.DisplayPos.Y;
        var bottom = drawData.DisplayPos.Y + drawData.DisplaySize.Y;
        // Same layout as imgui_impl_wgpu.cpp. That array is the transpose of a column-vector
        // matrix written row by row, which is the column-major storage WGSL reads.
        Span<float> mvp =
        [
            2f / (right - left), 0, 0, 0,
            0, 2f / (top - bottom), 0, 0,
            0, 0, 0.5f, 0,
            (right + left) / (left - right), (top + bottom) / (bottom - top), 0.5f, 1f,
        ];

        var gamma = _format is WGPUTextureFormat.BGRA8UnormSrgb or WGPUTextureFormat.RGBA8UnormSrgb ? 2.2f : 1f;
        var uniform = new byte[80];
        fixed (byte* dst = uniform)
        {
            fixed (float* src = mvp)
                Buffer.MemoryCopy(src, dst, 64, 64);
            *(float*)(dst + 64) = gamma;
        }

        _queue.WriteBuffer(_uniforms!, 0, uniform);
        WebGpu.PInvoke.wgpuRenderPassEncoderSetViewport(pass.Handle, 0, 0, width, height, 0, 1);
        pass.SetPipeline(_pipeline!);
        if (frame.VertexBuffer is not null)
            pass.SetVertexBuffer(0, frame.VertexBuffer, 0, (ulong)frame.VertexCapacity);
        if (frame.IndexBuffer is not null)
        {
            WebGpu.PInvoke.wgpuRenderPassEncoderSetIndexBuffer(
                pass.Handle,
                frame.IndexBuffer.Handle,
                WGPUIndexFormat.Uint16,
                0,
                (ulong)frame.IndexCapacity
            );
        }

        pass.SetBindGroup(0, _commonLinear!);
        var blend = new WGPUColor();
        WebGpu.PInvoke.wgpuRenderPassEncoderSetBlendConstant(pass.Handle, &blend);
    }

    static ulong ViewId(TextureView view) => (ulong)(nuint)view.Handle.Handle;

    void UpdateTexture(ImTextureData tex)
    {
        if (tex.Status == ImGuiTextureStatus.WantCreate)
        {
            var descriptor = new WGPUTextureDescriptor
            {
                Dimension = WGPUTextureDimension._2D,
                Size = new WGPUExtent3D
                {
                    Width = (uint)tex.Width,
                    Height = (uint)tex.Height,
                    DepthOrArrayLayers = 1,
                },
                Format = WGPUTextureFormat.RGBA8Unorm,
                MipLevelCount = 1,
                SampleCount = 1,
                Usage = WGPUTextureUsage.CopyDst | WGPUTextureUsage.TextureBinding,
            };
            var texture = _device.CreateTexture(descriptor);
            var viewDescriptor = new WGPUTextureViewDescriptor
            {
                Format = WGPUTextureFormat.RGBA8Unorm,
                Dimension = WGPUTextureViewDimension._2D,
                MipLevelCount = 1,
                ArrayLayerCount = 1,
                Aspect = WGPUTextureAspect.All,
            };
            var view = texture.CreateView(viewDescriptor);
            var entries = stackalloc WGPUBindGroupEntry[1];
            entries[0] = new WGPUBindGroupEntry { Binding = 0, TextureView = view.Handle };
            var group = _device.CreateBindGroup(
                new WGPUBindGroupDescriptor
                {
                    Layout = _imageLayout!.Handle,
                    EntryCount = 1,
                    Entries = entries,
                }
            );
            _textures.Add(texture);
            _textureViews.Add(view);
            var viewId = ViewId(view);
            _imageBindGroups[viewId] = group;
            tex.TexID = viewId;
        }

        if (tex.Status is ImGuiTextureStatus.WantCreate or ImGuiTextureStatus.WantUpdates)
        {
            var viewHandle = tex.TexID;
            Texture? texture = null;
            var index = _textureViews.FindIndex(view => ViewId(view) == viewHandle);
            if (index >= 0)
                texture = _textures[index];
            if (texture is not null)
                WriteTexture(texture, tex);
            tex.Status = ImGuiTextureStatus.Ok;
        }

        if (tex.Status == ImGuiTextureStatus.WantDestroy && tex.UnusedFrames > 0)
        {
            var viewHandle = tex.TexID;
            if (_imageBindGroups.Remove(viewHandle, out var group))
                group.Dispose();
            var index = _textureViews.FindIndex(view => ViewId(view) == viewHandle);
            if (index >= 0)
            {
                _textureViews[index].Dispose();
                _textures[index].Dispose();
                _textureViews.RemoveAt(index);
                _textures.RemoveAt(index);
            }

            tex.TexID = 0;
            tex.Status = ImGuiTextureStatus.Destroyed;
        }
    }

    void WriteTexture(Texture texture, ImTextureData tex)
    {
        var width = tex.Width;
        var height = tex.Height;
        var row = width * tex.BytesPerPixel;
        var aligned = (row + 255) & ~255;
        var pixels = (byte*)tex.Pixels;
        byte[]? padded = null;
        void* data = pixels;
        var dataSize = (nuint)(aligned * height);
        if (aligned != row)
        {
            padded = new byte[aligned * height];
            for (var y = 0; y < height; y++)
            {
                new Span<byte>(pixels + y * row, row).CopyTo(padded.AsSpan(y * aligned, row));
            }

            dataSize = (nuint)padded.Length;
        }

        var destination = new WGPUTexelCopyTextureInfo
        {
            Texture = texture.Handle,
            Aspect = WGPUTextureAspect.All,
        };
        var layout = new WGPUTexelCopyBufferLayout { BytesPerRow = (uint)aligned, RowsPerImage = (uint)height };
        var size = new WGPUExtent3D { Width = (uint)width, Height = (uint)height, DepthOrArrayLayers = 1 };
        if (padded is null)
        {
            WebGpu.PInvoke.wgpuQueueWriteTexture(_queue.Handle, &destination, data, dataSize, &layout, &size);
            return;
        }

        fixed (byte* paddedPtr = padded)
            WebGpu.PInvoke.wgpuQueueWriteTexture(_queue.Handle, &destination, paddedPtr, dataSize, &layout, &size);
    }

    struct Frame
    {
        public GpuBuffer? VertexBuffer;
        public GpuBuffer? IndexBuffer;
        public int VertexCapacity;
        public int IndexCapacity;
        public int VertexUploaded;
        public int IndexUploaded;
    }
}
