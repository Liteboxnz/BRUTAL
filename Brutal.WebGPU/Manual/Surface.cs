using Brutal.GlfwApi;
using Brutal.GlfwApi.Cocoa;
using Brutal.GlfwApi.Wayland;
using Brutal.GlfwApi.Win32;
using Brutal.GlfwApi.X11;

namespace Brutal.WebGpuApi;

public sealed unsafe partial class Surface : GpuObject
{
    public WGPUSurface Handle => new(Raw);

    internal Surface(WGPUSurface handle, bool addRef) => Adopt(handle.Handle, addRef);

    public static Surface FromGlfwWindow(Instance instance, GlfwWindow window)
    {
        if (OperatingSystem.IsBrowser())
            return FromCanvas(instance, "#canvas");

        return Glfw.GetPlatform() switch
        {
            GlfwPlatform.Win32 => FromWin32(instance, window),
            GlfwPlatform.Cocoa => FromCocoa(instance, window),
            GlfwPlatform.Wayland => FromWayland(instance, window),
            GlfwPlatform.X11 => FromX11(instance, window),
            _ => throw new WebGpuException($"GLFW platform {Glfw.GetPlatform()} has no WebGPU surface."),
        };
    }

    public static Surface FromCanvas(Instance instance, string selector = "#canvas")
    {
        using var selectorText = new Utf8(selector);
        var source = new WGPUEmscriptenSurfaceSourceCanvasHTMLSelector { Selector = selectorText.View };
        var descriptor = new WGPUSurfaceDescriptor { NextInChain = (WGPUChainedStruct*)&source };
        return instance.CreateSurface(ref descriptor);
    }

    public static Surface FromWin32(Instance instance, GlfwWindow window)
    {
        var source = new WGPUSurfaceSourceWindowsHWND
        {
            Hinstance = (void*)GetModuleHandle(0),
            Hwnd = (void*)window.GetWin32Window(),
        };
        var descriptor = new WGPUSurfaceDescriptor { NextInChain = (WGPUChainedStruct*)&source };
        return instance.CreateSurface(ref descriptor);
    }

    public static Surface FromX11(Instance instance, GlfwWindow window)
    {
        var source = new WGPUSurfaceSourceXlibWindow
        {
            Display = (void*)X11Extensions.GetX11Display(),
            Window = window.GetX11Window(),
        };
        var descriptor = new WGPUSurfaceDescriptor { NextInChain = (WGPUChainedStruct*)&source };
        return instance.CreateSurface(ref descriptor);
    }

    public static Surface FromWayland(Instance instance, GlfwWindow window)
    {
        var source = new WGPUSurfaceSourceWaylandSurface
        {
            Display = (void*)WaylandExtensions.GetWaylandDisplay(),
            Surface = (void*)window.GetWaylandWindow(),
        };
        var descriptor = new WGPUSurfaceDescriptor { NextInChain = (WGPUChainedStruct*)&source };
        return instance.CreateSurface(ref descriptor);
    }

    public static Surface FromCocoa(Instance instance, GlfwWindow window)
    {
        var size = window.FramebufferSize;
        var layer = CocoaMetal.CreateLayer(window.GetCocoaWindow(), size.X, size.Y);
        var source = new WGPUSurfaceSourceMetalLayer { Layer = (void*)layer };
        var descriptor = new WGPUSurfaceDescriptor { NextInChain = (WGPUChainedStruct*)&source };
        return instance.CreateSurface(ref descriptor);
    }

    public void Configure(Device device, WGPUTextureFormat format, uint width, uint height)
    {
        var config = new WGPUSurfaceConfiguration
        {
            Device = device.Handle,
            Format = format,
            Usage = WGPUTextureUsage.RenderAttachment,
            Width = Math.Max(width, 1),
            Height = Math.Max(height, 1),
            PresentMode = WGPUPresentMode.Fifo,
            AlphaMode = WGPUCompositeAlphaMode.Auto,
        };
        WebGpu.PInvoke.wgpuSurfaceConfigure(Handle, &config);
    }

    public Texture Acquire()
    {
        var current = new WGPUSurfaceTexture();
        WebGpu.PInvoke.wgpuSurfaceGetCurrentTexture(Handle, &current);
        if (
            current.Status
            is not (
                WGPUSurfaceGetCurrentTextureStatus.SuccessOptimal
                or WGPUSurfaceGetCurrentTextureStatus.SuccessSuboptimal
            )
        )
            throw new WebGpuException($"Surface texture is {current.Status}.");
        return new Texture(current.Texture, addRef: false);
    }

    public void Present()
    {
        // emdawnwebgpu presents the canvas when the animation frame returns. Calling
        // wgpuSurfacePresent there aborts the runtime.
        if (OperatingSystem.IsBrowser())
            return;

        WebGpuException.ThrowIfError(WebGpu.PInvoke.wgpuSurfacePresent(Handle), "wgpuSurfacePresent");
    }

    protected override void AddRef() => WebGpu.PInvoke.wgpuSurfaceAddRef(Handle);

    protected override void Release() => WebGpu.PInvoke.wgpuSurfaceRelease(Handle);

    [LibraryImport("kernel32", EntryPoint = "GetModuleHandleW")]
    private static partial nint GetModuleHandle(nint moduleName);
}

static unsafe partial class CocoaMetal
{
    [LibraryImport("libSystem", StringMarshalling = StringMarshalling.Utf8)]
    private static partial nint dlopen(string path, int mode);

    [LibraryImport("libobjc", StringMarshalling = StringMarshalling.Utf8)]
    private static partial nint objc_getClass(string name);

    [LibraryImport("libobjc", StringMarshalling = StringMarshalling.Utf8)]
    private static partial nint sel_registerName(string name);

    [LibraryImport("libobjc", EntryPoint = "objc_msgSend")]
    private static partial nint Send(nint receiver, nint selector);

    [LibraryImport("libobjc", EntryPoint = "objc_msgSend")]
    private static partial void SendPtr(nint receiver, nint selector, nint arg);

    [LibraryImport("libobjc", EntryPoint = "objc_msgSend")]
    private static partial void SendBool(nint receiver, nint selector, byte arg);

    [LibraryImport("libobjc", EntryPoint = "objc_msgSend")]
    private static partial double SendDouble(nint receiver, nint selector);

    [LibraryImport("libobjc", EntryPoint = "objc_msgSend")]
    private static partial void SendDoubleArg(nint receiver, nint selector, double arg);

    [LibraryImport("libobjc", EntryPoint = "objc_msgSend")]
    private static partial void SendSize(nint receiver, nint selector, double width, double height);

    public static nint CreateLayer(nint nsWindow, int width, int height)
    {
        // CAMetalLayer is not registered until QuartzCore is loaded.
        dlopen("/System/Library/Frameworks/QuartzCore.framework/QuartzCore", 1);
        dlopen("/System/Library/Frameworks/AppKit.framework/AppKit", 1);

        var layer = Send(objc_getClass("CAMetalLayer"), sel_registerName("layer"));
        if (layer == 0)
            throw new WebGpuException("CAMetalLayer could not be created.");

        var view = Send(nsWindow, sel_registerName("contentView"));
        SendPtr(view, sel_registerName("setLayer:"), layer);
        SendBool(view, sel_registerName("setWantsLayer:"), 1);

        var scale = SendDouble(nsWindow, sel_registerName("backingScaleFactor"));
        if (scale <= 0)
            scale = 1;
        SendDoubleArg(layer, sel_registerName("setContentsScale:"), scale);
        SendSize(layer, sel_registerName("setDrawableSize:"), Math.Max(width, 1), Math.Max(height, 1));
        return layer;
    }
}
