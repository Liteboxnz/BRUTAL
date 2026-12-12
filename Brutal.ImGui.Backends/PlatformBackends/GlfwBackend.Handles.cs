using Brutal.GlfwApi;
using Brutal.ImGuiApi;

namespace Brutal.ImGuiApi.Backends;

/// <summary>
/// Desktop GLFW platform for the shared ImGui handle API.
/// Input is queued on <see cref="ImGui.GetIO"/>, the same calls <see cref="ImGuiGlfwPlatform"/> makes.
/// </summary>
public sealed class GlfwBackend : IPlatformBackend
{
    public enum ClientApi
    {
        Unknown,
        OpenGL,
        Vulkan,
        Metal,
    }

    readonly ImGuiGlfwPlatform _platform;

    public GlfwBackend(GlfwWindow window, ClientApi clientApi)
    {
        _ = clientApi;
        var io = ImGui.GetIO();
        io.BackendPlatformName = "Brutal.ImGui.GlfwBackend";
        io.BackendFlags |= ImGuiBackendFlags.HasMouseCursors | ImGuiBackendFlags.HasSetMousePos;
        _platform = new ImGuiGlfwPlatform(window);
    }

    public void NewFrame() => _platform.NewFrame();

    public void Dispose()
    {
        _platform.Dispose();
        var io = ImGui.GetIO();
        io.BackendPlatformName = null;
        io.BackendFlags &= ~(ImGuiBackendFlags.HasMouseCursors | ImGuiBackendFlags.HasSetMousePos);
    }
}
