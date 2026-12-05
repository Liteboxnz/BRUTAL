using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Brutal.GlfwApi;

/// <summary>
/// Browser main-loop hook. GLFW's Emscripten port cannot run a blocking loop; the page has to
/// return to the JavaScript event loop. This is a separate type so a browser build can call
/// <c>emscripten_set_main_loop</c> without rebuilding the GLFW package.
/// </summary>
public static unsafe partial class GlfwEmscripten
{
    static Action? _loop;

    public static void SetMainLoop(Action loop, int fps = 0, bool simulateInfiniteLoop = true)
    {
        _loop = loop;
        EmscriptenSetMainLoop(&MainLoopThunk, fps, simulateInfiniteLoop ? 1 : 0);
    }

    [LibraryImport("emscripten", EntryPoint = "emscripten_set_main_loop")]
    private static partial void EmscriptenSetMainLoop(delegate* unmanaged[Cdecl]<void> function, int fps, int simulateInfiniteLoop);

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    static void MainLoopThunk() => _loop?.Invoke();
}
