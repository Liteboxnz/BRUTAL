namespace Brutal.WebGpuApi;

public static partial class WebGpu
{
    public const string DllName = "webgpu";

    public static partial class PInvoke
    {
        static PInvoke()
        {
            // The browser runtime resolves "webgpu" against the Emscripten/Emdawn imports.
            // Installing a resolver there would hide that default lookup.
            if (OperatingSystem.IsBrowser())
                return;

            var assembly = typeof(WebGpu).Assembly;
            var dll = Load(assembly);
            NativeLibrary.SetDllImportResolver(
                assembly,
                (libraryName, _, _) => libraryName == DllName ? dll : 0
            );
        }

        static nint Load(System.Reflection.Assembly assembly)
        {
            // wgpu-native is the implementation the samples are tested against. Dawn exports the
            // same webgpu.h names when it is built as a shared library.
            string[] candidates = OperatingSystem.IsWindows()
                ? ["wgpu_native", "dawn", "webgpu"]
                : OperatingSystem.IsMacOS()
                    ? ["libwgpu_native.dylib", "libwgpu.dylib", "libdawn.dylib", "wgpu_native", "dawn"]
                    : ["libwgpu_native.so", "libwgpu.so", "libdawn.so", "wgpu_native", "dawn"];

            foreach (var candidate in candidates)
            {
                if (NativeLibrary.TryLoad(candidate, assembly, DllImportSearchPath.AssemblyDirectory, out var handle))
                    return handle;
                if (NativeLibrary.TryLoad(candidate, assembly, DllImportSearchPath.ApplicationDirectory, out handle))
                    return handle;
                if (NativeLibrary.TryLoad(candidate, assembly, DllImportSearchPath.SafeDirectories, out handle))
                    return handle;
            }

            throw new DllNotFoundException(
                "Failed to load a WebGPU implementation. Place wgpu_native (or Dawn) next to the application. Tried: "
                    + string.Join(", ", candidates)
            );
        }
    }
}
