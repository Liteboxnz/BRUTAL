using System.Runtime.InteropServices;

namespace Brutal.ImGuiApi.FreeType;

/// <summary>
/// FreeType font loader compiled into the desktop <c>imgui</c> library.
/// Pass the result to <see cref="ImFontAtlas.SetFontLoader"/>.
/// </summary>
public static partial class ImGuiFreeType
{
    [LibraryImport("imgui", EntryPoint = "igFreeType_GetFontLoader")]
    private static partial nint GetFontLoaderNative();

    public static nint GetFontLoader() => GetFontLoaderNative();
}
