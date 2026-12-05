namespace Brutal.WebGpuApi;

public sealed unsafe class Adapter : GpuObject
{
    public WGPUAdapter Handle => new(Raw);

    internal Adapter(WGPUAdapter handle, bool addRef) => Adopt(handle.Handle, addRef);

    public string Info()
    {
        var info = new WGPUAdapterInfo();
        var status = WebGpu.PInvoke.wgpuAdapterGetInfo(Handle, &info);
        WebGpuException.ThrowIfError(status, "wgpuAdapterGetInfo");
        try
        {
            return $"{Utf8.ToManaged(info.Device)} ({Utf8.ToManaged(info.Description)}, {info.BackendType}, {info.AdapterType})";
        }
        finally
        {
            WebGpu.PInvoke.wgpuAdapterInfoFreeMembers(info);
        }
    }

    public Device RequestDevice(Instance instance)
    {
        if (OperatingSystem.IsBrowser())
            throw new WebGpuException(
                "RequestDevice cannot wait on the browser. Use RequestDevice(instance, callback) and return to the main loop."
            );

        Device? device = null;
        string? error = null;
        RequestDevice(
            instance,
            result => device = result,
            message => error = message,
            wait: true
        );
        return device ?? throw new WebGpuException(error ?? "RequestDevice failed.");
    }

    public void RequestDevice(Instance instance, Action<Device?> completed, Action<string>? onError = null) =>
        RequestDevice(instance, completed, onError, wait: false);

    void RequestDevice(Instance instance, Action<Device?> completed, Action<string>? onError, bool wait)
    {
        var sink = new Device.ErrorSink();
        var sinkHandle = GCHandle.Alloc(sink);
        var slot = new DeviceSlot(completed, onError, sink, sinkHandle);
        var slotHandle = GCHandle.Alloc(slot);

        var descriptor = new WGPUDeviceDescriptor
        {
            DeviceLostCallbackInfo = new WGPUDeviceLostCallbackInfo
            {
                Mode = WGPUCallbackMode.AllowSpontaneous,
                Callback = &Device.OnDeviceLost,
                Userdata1 = (void*)GCHandle.ToIntPtr(sinkHandle),
            },
            UncapturedErrorCallbackInfo = new WGPUUncapturedErrorCallbackInfo
            {
                Callback = &Device.OnUncapturedError,
                Userdata1 = (void*)GCHandle.ToIntPtr(sinkHandle),
            },
        };
        var info = new WGPURequestDeviceCallbackInfo
        {
            Mode = OperatingSystem.IsBrowser()
                ? WGPUCallbackMode.AllowProcessEvents
                : WGPUCallbackMode.AllowSpontaneous,
            Callback = &OnRequestDevice,
            Userdata1 = (void*)GCHandle.ToIntPtr(slotHandle),
        };

        var future = WebGpu.PInvoke.wgpuAdapterRequestDevice(Handle, &descriptor, info);
        if (!wait || slot.Done)
            return;

        instance.ProcessEvents();
        if (!slot.Done)
            instance.Wait(future);
        if (!slot.Done)
            throw new WebGpuException("RequestDevice did not complete.");
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    static void OnRequestDevice(
        WGPURequestDeviceStatus status,
        WGPUDevice device,
        WGPUStringView message,
        void* userdata1,
        void* userdata2
    )
    {
        var slotHandle = GCHandle.FromIntPtr((nint)userdata1);
        var slot = (DeviceSlot)slotHandle.Target!;
        slotHandle.Free();
        slot.Done = true;

        if (status == WGPURequestDeviceStatus.Success && !device.IsNull)
        {
            var wrapped = new Device(device, addRef: false, slot.Sink, slot.SinkHandle);
            slot.Completed(wrapped);
            return;
        }

        slot.SinkHandle.Free();
        slot.OnError?.Invoke(Utf8.ToManaged(message));
        if (!device.IsNull)
            WebGpu.PInvoke.wgpuDeviceRelease(device);
        slot.Completed(null);
    }

    protected override void AddRef() => WebGpu.PInvoke.wgpuAdapterAddRef(Handle);

    protected override void Release() => WebGpu.PInvoke.wgpuAdapterRelease(Handle);

    sealed class DeviceSlot(Action<Device?> completed, Action<string>? onError, Device.ErrorSink sink, GCHandle sinkHandle)
    {
        public readonly Action<Device?> Completed = completed;
        public readonly Action<string>? OnError = onError;
        public readonly Device.ErrorSink Sink = sink;
        public readonly GCHandle SinkHandle = sinkHandle;
        public volatile bool Done;
    }
}
