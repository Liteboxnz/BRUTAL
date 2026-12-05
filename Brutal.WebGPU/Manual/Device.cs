namespace Brutal.WebGpuApi;

public sealed unsafe class Device : GpuObject
{
    internal sealed class ErrorSink
    {
        public string? LastError;
    }

    readonly ErrorSink _sink;
    readonly GCHandle _sinkHandle;

    public WGPUDevice Handle => new(Raw);
    public string? LastError => _sink.LastError;

    internal Device(WGPUDevice handle, bool addRef, ErrorSink sink, GCHandle sinkHandle)
    {
        _sink = sink;
        _sinkHandle = sinkHandle;
        Adopt(handle.Handle, addRef);
    }

    public Queue Queue => new(WebGpu.PInvoke.wgpuDeviceGetQueue(Handle), addRef: false);

    public ShaderModule CreateShaderModule(string wgsl)
    {
        using var code = new Utf8(wgsl);
        var source = new WGPUShaderSourceWGSL { Code = code.View };
        var descriptor = new WGPUShaderModuleDescriptor { NextInChain = (WGPUChainedStruct*)&source };
        var handle = WebGpu.PInvoke.wgpuDeviceCreateShaderModule(Handle, &descriptor);
        return new ShaderModule(handle, addRef: false);
    }

    public GpuBuffer CreateBuffer(WGPUBufferUsage usage, ulong size, bool mappedAtCreation = false)
    {
        var descriptor = new WGPUBufferDescriptor
        {
            Usage = usage,
            Size = size,
            MappedAtCreation = mappedAtCreation ? 1u : 0u,
        };
        return new GpuBuffer(WebGpu.PInvoke.wgpuDeviceCreateBuffer(Handle, &descriptor), addRef: false);
    }

    public Texture CreateTexture(in WGPUTextureDescriptor descriptor)
    {
        fixed (WGPUTextureDescriptor* desc = &descriptor)
            return new Texture(WebGpu.PInvoke.wgpuDeviceCreateTexture(Handle, desc), addRef: false);
    }

    public Sampler CreateSampler(in WGPUSamplerDescriptor descriptor)
    {
        fixed (WGPUSamplerDescriptor* desc = &descriptor)
            return new Sampler(WebGpu.PInvoke.wgpuDeviceCreateSampler(Handle, desc), addRef: false);
    }

    public BindGroupLayout CreateBindGroupLayout(in WGPUBindGroupLayoutDescriptor descriptor)
    {
        fixed (WGPUBindGroupLayoutDescriptor* desc = &descriptor)
            return new BindGroupLayout(WebGpu.PInvoke.wgpuDeviceCreateBindGroupLayout(Handle, desc), addRef: false);
    }

    public BindGroup CreateBindGroup(in WGPUBindGroupDescriptor descriptor)
    {
        fixed (WGPUBindGroupDescriptor* desc = &descriptor)
            return new BindGroup(WebGpu.PInvoke.wgpuDeviceCreateBindGroup(Handle, desc), addRef: false);
    }

    public PipelineLayout CreatePipelineLayout(in WGPUPipelineLayoutDescriptor descriptor)
    {
        fixed (WGPUPipelineLayoutDescriptor* desc = &descriptor)
            return new PipelineLayout(WebGpu.PInvoke.wgpuDeviceCreatePipelineLayout(Handle, desc), addRef: false);
    }

    public RenderPipeline CreateRenderPipeline(in WGPURenderPipelineDescriptor descriptor)
    {
        fixed (WGPURenderPipelineDescriptor* desc = &descriptor)
            return new RenderPipeline(WebGpu.PInvoke.wgpuDeviceCreateRenderPipeline(Handle, desc), addRef: false);
    }

    public CommandEncoder CreateCommandEncoder()
    {
        var descriptor = new WGPUCommandEncoderDescriptor();
        return new CommandEncoder(WebGpu.PInvoke.wgpuDeviceCreateCommandEncoder(Handle, &descriptor), addRef: false);
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    internal static void OnDeviceLost(WGPUDevice* device, WGPUDeviceLostReason reason, WGPUStringView message, void* userdata1, void* userdata2)
    {
        if (userdata1 is null)
            return;
        var sink = (ErrorSink)GCHandle.FromIntPtr((nint)userdata1).Target!;
        sink.LastError = $"{reason}: {Utf8.ToManaged(message)}";
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    internal static void OnUncapturedError(WGPUDevice* device, WGPUErrorType type, WGPUStringView message, void* userdata1, void* userdata2)
    {
        if (userdata1 is null)
            return;
        var sink = (ErrorSink)GCHandle.FromIntPtr((nint)userdata1).Target!;
        sink.LastError = $"{type}: {Utf8.ToManaged(message)}";
    }

    protected override void AddRef() => WebGpu.PInvoke.wgpuDeviceAddRef(Handle);

    protected override void Release()
    {
        WebGpu.PInvoke.wgpuDeviceRelease(Handle);
        if (_sinkHandle.IsAllocated)
            _sinkHandle.Free();
    }
}
