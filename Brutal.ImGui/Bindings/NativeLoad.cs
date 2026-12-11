using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Brutal.ImGuiApi;

/// <summary>
/// Loads <c>imgui</c> from the usual probe path, then from this repo's
/// <c>imgui/dist/native</c> install. The second path is recorded when the bindings
/// are compiled, so a file-based <c>dotnet run</c> finds the library without an extra copy step.
/// </summary>
static class NativeLoad
{
    [ModuleInitializer]
    internal static void Init()
    {
        if (OperatingSystem.IsBrowser())
            return;

        NativeLibrary.SetDllImportResolver(typeof(NativeLoad).Assembly, Resolve);
    }

    static nint Resolve(string libraryName, Assembly assembly, DllImportSearchPath? searchPath)
    {
        if (!string.Equals(libraryName, "imgui", StringComparison.Ordinal))
            return 0;

        var root = assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
            .FirstOrDefault(attribute => attribute.Key == "ImGuiNativeRoot")
            ?.Value;
        if (string.IsNullOrEmpty(root))
            return 0;

        var file = Path.Combine(root, Rid(), FileName());
        return File.Exists(file) && NativeLibrary.TryLoad(file, out var handle) ? handle : 0;
    }

    static string Rid()
    {
        if (OperatingSystem.IsWindows())
            return "win-x64";
        if (OperatingSystem.IsLinux())
            return "linux-x64";
        // OSArchitecture stays Arm64 for an x64 process under Rosetta. The dylib
        // has to match the process that calls dlopen.
        return RuntimeInformation.ProcessArchitecture == Architecture.Arm64 ? "osx-arm64" : "osx-x64";
    }

    static string FileName()
    {
        if (OperatingSystem.IsWindows())
            return "imgui.dll";
        if (OperatingSystem.IsLinux())
            return "libimgui.so";
        return "libimgui.dylib";
    }
}
