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

    public int RefCount => Native.TextureGetRefCount(_handle);

    public int UpdateCount => Native.TextureGetUpdateCount(_handle);

    public int Pitch => Width * BytesPerPixel;

    public TextureRect UpdateRect
    {
        get
        {
            Native.TextureGetUpdateRect(_handle, out var x, out var y, out var w, out var h);
            return new TextureRect(x, y, w, h);
        }
    }

    public TextureRect GetUpdate(int index)
    {
        Native.TextureGetUpdate(_handle, index, out var x, out var y, out var w, out var h);
        return new TextureRect(x, y, w, h);
    }

    public nint GetPixelsAt(int x, int y) => Native.TextureGetPixelsAt(_handle, x, y);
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

    public void SetFontLoader(nint fontLoader) => Native.FontAtlasSetFontLoader(_handle, fontLoader);

    public ImFont AddFontDefault(ImFontConfig config = default)
    {
        _ = config;
        return new ImFont(Native.FontAtlasAddFontDefault(_handle));
    }

    public ImFont AddFontFromFileTTF(string filename, float sizePixels, ImFontConfig config, ReadOnlySpan<uint> glyphRanges)
    {
        _ = config;
        return AddFontFromFileTTF(filename, sizePixels, glyphRanges);
    }

    public unsafe ImFont AddFontFromFileTTF(ReadOnlySpan<byte> filename, float sizePixels, ReadOnlySpan<uint> glyphRanges = default)
    {
        var name = stackalloc byte[filename.Length + 1];
        Utf8.Terminate(filename, new Span<byte>(name, filename.Length + 1));
        if (glyphRanges.IsEmpty)
            return new ImFont(Native.FontAtlasAddFontFromFileTtf(_handle, (nint)name, sizePixels, 0));

        fixed (uint* ranges = glyphRanges)
            return new ImFont(Native.FontAtlasAddFontFromFileTtf(_handle, (nint)name, sizePixels, (nint)ranges));
    }

    public ImFont AddFontFromFileTTF(string filename, float sizePixels, ReadOnlySpan<uint> glyphRanges = default)
    {
        var bytes = System.Text.Encoding.UTF8.GetBytes(filename);
        return AddFontFromFileTTF(bytes, sizePixels, glyphRanges);
    }
}

public readonly struct ImFont
{
    private readonly nint _handle;

    internal ImFont(nint handle) => _handle = handle;

    public nint Handle => _handle;

    public bool IsNull => _handle == 0;
}

public readonly struct ImGuiViewport
{
    private readonly nint _handle;

    public ImGuiViewport(nint handle) => _handle = handle;

    public nint Handle => _handle;

    public bool IsNull => _handle == 0;

    public uint ID => Native.ViewportGetId(_handle);

    public ImGuiViewportFlags Flags => (ImGuiViewportFlags)Native.ViewportGetFlags(_handle);

    public Vec2 Pos
    {
        get
        {
            Native.ViewportGetPos(_handle, out var x, out var y);
            return new Vec2(x, y);
        }
    }

    public Vec2 Size
    {
        get
        {
            Native.ViewportGetSize(_handle, out var x, out var y);
            return new Vec2(x, y);
        }
    }

    public Vec2 WorkPos
    {
        get
        {
            Native.ViewportGetWorkPos(_handle, out var x, out var y);
            return new Vec2(x, y);
        }
    }

    public Vec2 WorkSize
    {
        get
        {
            Native.ViewportGetWorkSize(_handle, out var x, out var y);
            return new Vec2(x, y);
        }
    }

    public ImDrawData DrawData => new(Native.ViewportGetDrawData(_handle));
}
