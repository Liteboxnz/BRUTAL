/*
 * DemoWebGpuImGui
 *
 * Dear ImGui on GLFW and WebGPU: one window and a button. The renderer backend is the C# port of
 * imgui_impl_wgpu. Press Escape to close it.
 *
 * Place wgpu_native (or Dawn) next to the application. See Hello/HelloWebGpu.cs.
 * Ahwoo.Brutal.Glfw is excluded because ImGui.Backends pulls it and WebGPU already
 * references the local Brutal.Glfw project. Both assemblies are named Brutal.Glfw.
 */

#:property AllowUnsafeBlocks=true
#:project ../../Brutal.WebGPU/Brutal.WebGPU.csproj
#:project ../../Brutal.ImGui.Backends/WebGpu.csproj
#:package Ahwoo.Brutal.ImGui@2026.10.3
#:package Ahwoo.Brutal.ImGui.Backends@2026.10.3
#:package Ahwoo.Brutal.Glfw@2026.10.5 ExcludeAssets=all
#:package Ahwoo.Brutal.Numerics@2026.10.2

using Brutal.GlfwApi;
using Brutal.ImGuiApi;
using Brutal.ImGuiApi.Backends;
using Brutal.Numerics;
using Brutal.WebGpuApi;

if (!Glfw.Init())
{
    var errorCode = Glfw.GetError(out var errorMessage);
    throw new InvalidOperationException($"Failed to initialize GLFW: {errorCode}, {errorMessage}");
}

var context = ImGui.CreateContext();
try
{
    Run();
}
finally
{
    ImGui.DestroyContext(context);
    Glfw.Terminate();
}

static unsafe void Run()
{
    Glfw.WindowHint(GlfwWindowHint.ClientApi, Glfw.Constants.GLFW_NO_API);
    Glfw.WindowHint(GlfwWindowHint.Resizable, Glfw.Constants.GLFW_FALSE);

    using var window = Glfw.CreateWindow(
        new GlfwWindow.CreateInfo { Title = "Demo WebGPU ImGui", Size = new int2(800, 600) }
    );
    window.OnKey += (handle, key, _, _, _) =>
    {
        if (key == GlfwKey.Escape)
            handle.ShouldClose = true;
    };

    ImGui.GetIO().IniFilename = null;

    using var instance = Instance.Create();
    using var surface = Surface.FromGlfwWindow(instance, window);
    using var adapter = instance.RequestAdapter();
    using var device = adapter.RequestDevice(instance);
    using var queue = device.Queue;
    var format = PreferredFormat(surface, adapter);
    var size = window.FramebufferSize;
    surface.Configure(device, format, (uint)size.X, (uint)size.Y);

    using var glfwBackend = new GlfwBackend(window, GlfwBackend.ClientApi.Unknown);
    using var backend = new WebGpuBackend(
        new WebGpuBackend.CreateInfo
        {
            Device = device,
            Queue = queue,
            RenderTargetFormat = format,
            FramesInFlight = 2,
        }
    );

    var clicks = 0;
    var clear = new WGPUColor { R = 0.1, G = 0.12, B = 0.14, A = 1 };
    while (!window.ShouldClose)
    {
        Glfw.PollEvents();
        instance.ProcessEvents();

        glfwBackend.NewFrame();
        backend.NewFrame();
        ImGui.NewFrame();
        ImGui.SetNextWindowSize(new float2(320, 120), ImGuiCond.FirstUseEver);
        if (ImGui.Begin("WebGPU"u8))
        {
            ImGui.Text("Hello from WebGPU"u8);
            if (ImGui.Button("Click me"u8))
                clicks++;
            ImGui.Text($"Clicks: {clicks}");
        }

        ImGui.End();
        ImGui.Render();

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
        backend.RenderDrawData(ImGui.GetDrawData(), pass);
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
