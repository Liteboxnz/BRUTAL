namespace Brutal.ImGuiApi;

/// <summary>
/// A texture Dear ImGui wants the renderer to create, update, or destroy.
/// Status and the texture id are changed through <c>SetStatus</c> and <c>SetTexID</c>.
/// </summary>
public readonly struct ImTextureData
{
    private readonly nint _handle;

    internal ImTextureData(nint handle) => _handle = handle;

    public nint Handle => _handle;

    public bool IsNull => _handle == 0;

    public ImGuiTextureStatus Status
    {
        get => (ImGuiTextureStatus)Native.TextureGetStatus(_handle);
        set => Native.TextureSetStatus(_handle, (int)value);
    }

    public ulong TexID
    {
        get => Native.TextureGetTexId(_handle);
        set => Native.TextureSetTexId(_handle, value);
    }

    public ImGuiTextureFormat Format => (ImGuiTextureFormat)Native.TextureGetFormat(_handle);

    public int Width => Native.TextureGetWidth(_handle);

    public int Height => Native.TextureGetHeight(_handle);

    public int BytesPerPixel => Native.TextureGetBytesPerPixel(_handle);

    public nint Pixels => Native.TextureGetPixels(_handle);

    public int UnusedFrames => Native.TextureGetUnusedFrames(_handle);

    public int Pitch => Width * BytesPerPixel;

    public TextureRect UpdateRect
    {
        get
        {
            Native.TextureGetUpdateRect(_handle, out var x, out var y, out var w, out var h);
            return new TextureRect(x, y, w, h);
        }
    }
}

public readonly struct TextureRect
{
    public TextureRect(int x, int y, int width, int height)
    {
        X = x;
        Y = y;
        Width = width;
        Height = height;
    }

    public int X { get; }
    public int Y { get; }
    public int Width { get; }
    public int Height { get; }
}

public readonly struct ImFontAtlas
{
    private readonly nint _handle;

    internal ImFontAtlas(nint handle) => _handle = handle;

    public nint Handle => _handle;

    public bool IsNull => _handle == 0;

    public ImTextureData TexData => new(Native.FontAtlasGetTexData(_handle));

    public ulong TexID => Native.FontAtlasGetTexId(_handle);
}
