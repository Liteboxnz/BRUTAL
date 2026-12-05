namespace Brutal.WebGpuApi;

public sealed unsafe class Instance : GpuObject
{
    public WGPUInstance Handle => new(Raw);

    Instance(WGPUInstance handle, bool addRef) => Adopt(handle.Handle, addRef);

    public static Instance Create(WGPUInstanceDescriptor? descriptor = null)
    {
        if (descriptor is { } value)
        {
            var copy = value;
            return new Instance(WebGpu.PInvoke.wgpuCreateInstance(&copy), addRef: false);
        }

        return new Instance(WebGpu.PInvoke.wgpuCreateInstance(null), addRef: false);
    }

    /// <summary>
    /// Desktop path. Waits until the adapter callback has run. The browser has no blocking wait;
    /// use <see cref="RequestAdapter(Action{Adapter?}, string?)"/> there.
    /// </summary>
    public Adapter RequestAdapter(WGPURequestAdapterOptions? options = null)
    {
        if (OperatingSystem.IsBrowser())
            throw new WebGpuException(
                "RequestAdapter cannot wait on the browser. Pass a callback and return to the main loop."
            );

        Adapter? adapter = null;
        string? error = null;
        var done = false;
        RequestAdapter(
            result =>
            {
                adapter = result;
                done = true;
            },
            null,
            options,
            message => error = message
        );

        if (!done)
            throw new WebGpuException(error ?? "RequestAdapter did not complete.");
        return adapter ?? throw new WebGpuException(error ?? "No WebGPU adapter.");
    }

    public void RequestAdapter(
        Action<Adapter?> completed,
        string? errorMessage = null,
        WGPURequestAdapterOptions? options = null,
        Action<string>? onError = null
    )
    {
        var slot = new AdapterSlot(completed, onError);
        var gch = GCHandle.Alloc(slot);
        var info = new WGPURequestAdapterCallbackInfo
        {
            Mode = OperatingSystem.IsBrowser()
                ? WGPUCallbackMode.AllowProcessEvents
                : WGPUCallbackMode.AllowSpontaneous,
            Callback = &OnRequestAdapter,
            Userdata1 = (void*)GCHandle.ToIntPtr(gch),
        };

        WGPUFuture future;
        if (options is { } value)
        {
            var copy = value;
            future = WebGpu.PInvoke.wgpuInstanceRequestAdapter(Handle, &copy, info);
        }
        else
        {
            future = WebGpu.PInvoke.wgpuInstanceRequestAdapter(Handle, null, info);
        }

        if (OperatingSystem.IsBrowser())
            return;

        if (!slot.Done)
            WebGpu.PInvoke.wgpuInstanceProcessEvents(Handle);
        if (!slot.Done)
            Wait(future);
    }

    public void ProcessEvents() => WebGpu.PInvoke.wgpuInstanceProcessEvents(Handle);

    public Surface CreateSurface(ref WGPUSurfaceDescriptor descriptor)
    {
        fixed (WGPUSurfaceDescriptor* desc = &descriptor)
        {
            var handle = WebGpu.PInvoke.wgpuInstanceCreateSurface(Handle, desc);
            return new Surface(handle, addRef: false);
        }
    }

    public void Wait(WGPUFuture future)
    {
        var info = new WGPUFutureWaitInfo { Future = future };
        var status = WebGpu.PInvoke.wgpuInstanceWaitAny(Handle, 1, &info, ulong.MaxValue);
        if (status != WGPUWaitStatus.Success)
            throw new WebGpuException($"wgpuInstanceWaitAny returned {status}.");
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    static void OnRequestAdapter(
        WGPURequestAdapterStatus status,
        WGPUAdapter adapter,
        WGPUStringView message,
        void* userdata1,
        void* userdata2
    )
    {
        var gch = GCHandle.FromIntPtr((nint)userdata1);
        var slot = (AdapterSlot)gch.Target!;
        gch.Free();
        slot.Done = true;
        if (status == WGPURequestAdapterStatus.Success && !adapter.IsNull)
            slot.Completed(new Adapter(adapter, addRef: false));
        else
        {
            slot.OnError?.Invoke(Utf8.ToManaged(message));
            if (!adapter.IsNull)
                WebGpu.PInvoke.wgpuAdapterRelease(adapter);
            slot.Completed(null);
        }
    }

    protected override void AddRef() => WebGpu.PInvoke.wgpuInstanceAddRef(Handle);

    protected override void Release() => WebGpu.PInvoke.wgpuInstanceRelease(Handle);

    sealed class AdapterSlot(Action<Adapter?> completed, Action<string>? onError)
    {
        public readonly Action<Adapter?> Completed = completed;
        public readonly Action<string>? OnError = onError;
        public bool Done;
    }
}
