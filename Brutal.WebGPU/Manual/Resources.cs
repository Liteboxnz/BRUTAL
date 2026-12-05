namespace Brutal.WebGpuApi;

public sealed class Queue : GpuObject
{
    public WGPUQueue Handle => new(Raw);

    internal Queue(WGPUQueue handle, bool addRef) => Adopt(handle.Handle, addRef);

    public unsafe void Submit(ReadOnlySpan<WGPUCommandBuffer> commands)
    {
        fixed (WGPUCommandBuffer* ptr = commands)
            WebGpu.PInvoke.wgpuQueueSubmit(Handle, (nuint)commands.Length, ptr);
    }

    public unsafe void WriteBuffer(GpuBuffer buffer, ulong offset, ReadOnlySpan<byte> data)
    {
        fixed (byte* ptr = data)
            WebGpu.PInvoke.wgpuQueueWriteBuffer(Handle, buffer.Handle, offset, ptr, (nuint)data.Length);
    }

    protected override void AddRef() => WebGpu.PInvoke.wgpuQueueAddRef(Handle);

    protected override void Release() => WebGpu.PInvoke.wgpuQueueRelease(Handle);
}

public sealed class ShaderModule : GpuObject
{
    public WGPUShaderModule Handle => new(Raw);

    internal ShaderModule(WGPUShaderModule handle, bool addRef) => Adopt(handle.Handle, addRef);

    protected override void AddRef() => WebGpu.PInvoke.wgpuShaderModuleAddRef(Handle);

    protected override void Release() => WebGpu.PInvoke.wgpuShaderModuleRelease(Handle);
}

public sealed class GpuBuffer : GpuObject
{
    public WGPUBuffer Handle => new(Raw);

    internal GpuBuffer(WGPUBuffer handle, bool addRef) => Adopt(handle.Handle, addRef);

    protected override void AddRef() => WebGpu.PInvoke.wgpuBufferAddRef(Handle);

    protected override void Release() => WebGpu.PInvoke.wgpuBufferRelease(Handle);
}

public sealed unsafe class Texture : GpuObject
{
    public WGPUTexture Handle => new(Raw);

    internal Texture(WGPUTexture handle, bool addRef) => Adopt(handle.Handle, addRef);

    public TextureView CreateView()
    {
        var descriptor = new WGPUTextureViewDescriptor();
        return new TextureView(WebGpu.PInvoke.wgpuTextureCreateView(Handle, &descriptor), addRef: false);
    }

    public unsafe TextureView CreateView(in WGPUTextureViewDescriptor descriptor)
    {
        fixed (WGPUTextureViewDescriptor* desc = &descriptor)
            return new TextureView(WebGpu.PInvoke.wgpuTextureCreateView(Handle, desc), addRef: false);
    }

    protected override void AddRef() => WebGpu.PInvoke.wgpuTextureAddRef(Handle);

    protected override void Release() => WebGpu.PInvoke.wgpuTextureRelease(Handle);
}

public sealed class TextureView : GpuObject
{
    public WGPUTextureView Handle => new(Raw);

    internal TextureView(WGPUTextureView handle, bool addRef) => Adopt(handle.Handle, addRef);

    protected override void AddRef() => WebGpu.PInvoke.wgpuTextureViewAddRef(Handle);

    protected override void Release() => WebGpu.PInvoke.wgpuTextureViewRelease(Handle);
}

public sealed class Sampler : GpuObject
{
    public WGPUSampler Handle => new(Raw);

    internal Sampler(WGPUSampler handle, bool addRef) => Adopt(handle.Handle, addRef);

    protected override void AddRef() => WebGpu.PInvoke.wgpuSamplerAddRef(Handle);

    protected override void Release() => WebGpu.PInvoke.wgpuSamplerRelease(Handle);
}

public sealed class BindGroupLayout : GpuObject
{
    public WGPUBindGroupLayout Handle => new(Raw);

    internal BindGroupLayout(WGPUBindGroupLayout handle, bool addRef) => Adopt(handle.Handle, addRef);

    protected override void AddRef() => WebGpu.PInvoke.wgpuBindGroupLayoutAddRef(Handle);

    protected override void Release() => WebGpu.PInvoke.wgpuBindGroupLayoutRelease(Handle);
}

public sealed class BindGroup : GpuObject
{
    public WGPUBindGroup Handle => new(Raw);

    internal BindGroup(WGPUBindGroup handle, bool addRef) => Adopt(handle.Handle, addRef);

    protected override void AddRef() => WebGpu.PInvoke.wgpuBindGroupAddRef(Handle);

    protected override void Release() => WebGpu.PInvoke.wgpuBindGroupRelease(Handle);
}

public sealed class PipelineLayout : GpuObject
{
    public WGPUPipelineLayout Handle => new(Raw);

    internal PipelineLayout(WGPUPipelineLayout handle, bool addRef) => Adopt(handle.Handle, addRef);

    protected override void AddRef() => WebGpu.PInvoke.wgpuPipelineLayoutAddRef(Handle);

    protected override void Release() => WebGpu.PInvoke.wgpuPipelineLayoutRelease(Handle);
}

public sealed class RenderPipeline : GpuObject
{
    public WGPURenderPipeline Handle => new(Raw);

    internal RenderPipeline(WGPURenderPipeline handle, bool addRef) => Adopt(handle.Handle, addRef);

    protected override void AddRef() => WebGpu.PInvoke.wgpuRenderPipelineAddRef(Handle);

    protected override void Release() => WebGpu.PInvoke.wgpuRenderPipelineRelease(Handle);
}

public sealed unsafe class CommandEncoder : GpuObject
{
    public WGPUCommandEncoder Handle => new(Raw);

    internal CommandEncoder(WGPUCommandEncoder handle, bool addRef) => Adopt(handle.Handle, addRef);

    public unsafe RenderPassEncoder BeginRenderPass(in WGPURenderPassDescriptor descriptor)
    {
        fixed (WGPURenderPassDescriptor* desc = &descriptor)
        {
            var pass = WebGpu.PInvoke.wgpuCommandEncoderBeginRenderPass(Handle, desc);
            return new RenderPassEncoder(pass, addRef: false);
        }
    }

    public CommandBuffer Finish()
    {
        var descriptor = new WGPUCommandBufferDescriptor();
        return new CommandBuffer(WebGpu.PInvoke.wgpuCommandEncoderFinish(Handle, &descriptor), addRef: false);
    }

    protected override void AddRef() => WebGpu.PInvoke.wgpuCommandEncoderAddRef(Handle);

    protected override void Release() => WebGpu.PInvoke.wgpuCommandEncoderRelease(Handle);
}

public sealed class CommandBuffer : GpuObject
{
    public WGPUCommandBuffer Handle => new(Raw);

    internal CommandBuffer(WGPUCommandBuffer handle, bool addRef) => Adopt(handle.Handle, addRef);

    protected override void AddRef() => WebGpu.PInvoke.wgpuCommandBufferAddRef(Handle);

    protected override void Release() => WebGpu.PInvoke.wgpuCommandBufferRelease(Handle);
}

public sealed unsafe class RenderPassEncoder : GpuObject
{
    public WGPURenderPassEncoder Handle => new(Raw);

    internal RenderPassEncoder(WGPURenderPassEncoder handle, bool addRef) => Adopt(handle.Handle, addRef);

    public void SetPipeline(RenderPipeline pipeline) =>
        WebGpu.PInvoke.wgpuRenderPassEncoderSetPipeline(Handle, pipeline.Handle);

    public void SetBindGroup(uint group, BindGroup bindGroup) =>
        WebGpu.PInvoke.wgpuRenderPassEncoderSetBindGroup(Handle, group, bindGroup.Handle, 0, null);

    public unsafe void SetVertexBuffer(uint slot, GpuBuffer buffer, ulong offset, ulong size) =>
        WebGpu.PInvoke.wgpuRenderPassEncoderSetVertexBuffer(Handle, slot, buffer.Handle, offset, size);

    public void Draw(uint vertexCount, uint instanceCount = 1, uint firstVertex = 0, uint firstInstance = 0) =>
        WebGpu.PInvoke.wgpuRenderPassEncoderDraw(Handle, vertexCount, instanceCount, firstVertex, firstInstance);

    public void End() => WebGpu.PInvoke.wgpuRenderPassEncoderEnd(Handle);

    protected override void AddRef() => WebGpu.PInvoke.wgpuRenderPassEncoderAddRef(Handle);

    protected override void Release() => WebGpu.PInvoke.wgpuRenderPassEncoderRelease(Handle);
}
