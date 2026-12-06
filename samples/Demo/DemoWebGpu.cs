/*
 * DemoWebGpu
 *
 * Draws a coloured triangle with WebGPU and GLFW. The shader is WGSL.
 * Press Escape to close it.
 *
 * Place wgpu_native (or Dawn) next to the application. See Hello/HelloWebGpu.cs.
 * Ahwoo.Brutal.Glfw is excluded because WebGPU references the local Brutal.Glfw project.
 * A browser build cannot block in this loop; samples/WebGpuBrowser drives the same kind of
 * frame from emscripten_set_main_loop.
 */

#:property AllowUnsafeBlocks=true
#:project ../../Brutal.WebGPU/Brutal.WebGPU.csproj
#:package Ahwoo.Brutal.Glfw@2026.10.5 ExcludeAssets=all
#:package Ahwoo.Brutal.Numerics@2026.10.2

using Brutal.GlfwApi;
using Brutal.Numerics;
using Brutal.WebGpuApi;

if (!Glfw.Init())
{
    var errorCode = Glfw.GetError(out var errorMessage);
    throw new InvalidOperationException($"Failed to initialize GLFW: {errorCode}, {errorMessage}");
}

try
{
    Run();
}
finally
{
    Glfw.Terminate();
}

static unsafe void Run()
{
    Glfw.WindowHint(GlfwWindowHint.ClientApi, Glfw.Constants.GLFW_NO_API);
    Glfw.WindowHint(GlfwWindowHint.Resizable, Glfw.Constants.GLFW_FALSE);

    using var window = Glfw.CreateWindow(new GlfwWindow.CreateInfo { Title = "Demo WebGPU", Size = new int2(640, 480) });
    window.OnKey += (handle, key, _, _, _) =>
    {
        if (key == GlfwKey.Escape)
            handle.ShouldClose = true;
    };

    using var instance = Instance.Create();
    using var surface = Surface.FromGlfwWindow(instance, window);
    using var adapter = instance.RequestAdapter();
    Console.WriteLine(adapter.Info());
    using var device = adapter.RequestDevice(instance);
    using var queue = device.Queue;

    var format = PreferredFormat(surface, adapter);
    var size = window.FramebufferSize;
    surface.Configure(device, format, (uint)size.X, (uint)size.Y);

    using var shader = device.CreateShaderModule(
        """
        struct VertexOutput {
            @builtin(position) position: vec4<f32>,
            @location(0) color: vec3<f32>,
        };

        @vertex
        fn vs(@location(0) position: vec2<f32>, @location(1) color: vec3<f32>) -> VertexOutput {
            var output: VertexOutput;
            output.position = vec4<f32>(position, 0.0, 1.0);
            output.color = color;
            return output;
        }

        @fragment
        fn fs(input: VertexOutput) -> @location(0) vec4<f32> {
            return vec4<f32>(input.color, 1.0);
        }
        """
    );

    float[] vertices =
    [
        0f, 0.6f, 1f, 0.2f, 0.2f,
        -0.6f, -0.5f, 0.2f, 1f, 0.3f,
        0.6f, -0.5f, 0.2f, 0.4f, 1f,
    ];
    var vertexBytes = new byte[vertices.Length * sizeof(float)];
    Buffer.BlockCopy(vertices, 0, vertexBytes, 0, vertexBytes.Length);
    using var vertexBuffer = device.CreateBuffer(WGPUBufferUsage.CopyDst | WGPUBufferUsage.Vertex, (ulong)vertexBytes.Length);
    queue.WriteBuffer(vertexBuffer, 0, vertexBytes);

    var attributes = stackalloc WGPUVertexAttribute[2];
    attributes[0] = new WGPUVertexAttribute { Format = WGPUVertexFormat.Float32x2, Offset = 0, ShaderLocation = 0 };
    attributes[1] = new WGPUVertexAttribute { Format = WGPUVertexFormat.Float32x3, Offset = 8, ShaderLocation = 1 };
    var layout = new WGPUVertexBufferLayout
    {
        ArrayStride = 20,
        StepMode = WGPUVertexStepMode.Vertex,
        AttributeCount = 2,
        Attributes = attributes,
    };

    using var vsEntry = new Utf8("vs");
    using var fsEntry = new Utf8("fs");
    var target = new WGPUColorTargetState { Format = format, WriteMask = WGPUColorWriteMask.All };
    var fragment = new WGPUFragmentState
    {
        Module = shader.Handle,
        EntryPoint = fsEntry.View,
        TargetCount = 1,
        Targets = &target,
    };
    var pipelineDescriptor = new WGPURenderPipelineDescriptor
    {
        Vertex = new WGPUVertexState
        {
            Module = shader.Handle,
            EntryPoint = vsEntry.View,
            BufferCount = 1,
            Buffers = &layout,
        },
        Primitive = new WGPUPrimitiveState
        {
            Topology = WGPUPrimitiveTopology.TriangleList,
            FrontFace = WGPUFrontFace.CW,
            CullMode = WGPUCullMode.None,
        },
        Multisample = new WGPUMultisampleState(),
        Fragment = &fragment,
    };
    using var pipeline = device.CreateRenderPipeline(pipelineDescriptor);

    var clear = new WGPUColor { R = 0.08, G = 0.09, B = 0.12, A = 1 };
    while (!window.ShouldClose)
    {
        Glfw.PollEvents();
        instance.ProcessEvents();

        using var texture = surface.Acquire();
        using var view = texture.CreateView();
        using var encoder = device.CreateCommandEncoder();
        var color = new WGPURenderPassColorAttachment
        {
            View = view.Handle,
            LoadOp = WGPULoadOp.Clear,
            StoreOp = WGPUStoreOp.Store,
            ClearValue = clear,
        };
        var passDescriptor = new WGPURenderPassDescriptor { ColorAttachmentCount = 1, ColorAttachments = &color };
        using var pass = encoder.BeginRenderPass(passDescriptor);
        pass.SetPipeline(pipeline);
        pass.SetVertexBuffer(0, vertexBuffer, 0, (ulong)vertexBytes.Length);
        pass.Draw(3);
        pass.End();
        using var commands = encoder.Finish();
        queue.Submit([commands.Handle]);
        surface.Present();
    }
}

static unsafe WGPUTextureFormat PreferredFormat(Surface surface, Adapter adapter)
{
    var caps = new WGPUSurfaceCapabilities();
    var status = WebGpu.PInvoke.wgpuSurfaceGetCapabilities(surface.Handle, adapter.Handle, &caps);
    WebGpuException.ThrowIfError(status, "wgpuSurfaceGetCapabilities");
    var format = caps.FormatCount > 0 ? caps.Formats[0] : WGPUTextureFormat.BGRA8Unorm;
    WebGpu.PInvoke.wgpuSurfaceCapabilitiesFreeMembers(caps);
    return format;
}
