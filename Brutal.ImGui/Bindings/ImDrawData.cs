namespace Brutal.ImGuiApi;

/// <summary>
/// One frame of draw commands. Lists, clip rects, texture ids, and vertex buffers are read
/// through the C API, so wasm32 and 64-bit desktop share this type.
/// </summary>
public readonly struct ImDrawData
{
    private readonly nint _handle;

    internal ImDrawData(nint handle) => _handle = handle;

    /// <summary>Native <c>ImDrawData*</c>. Valid until the next <c>NewFrame</c>.</summary>
    public nint Handle => _handle;

    public bool IsNull => _handle == 0;

    public bool Valid => Native.DrawDataGetValid(_handle) != 0;

    public int TotalVtxCount => Native.DrawDataGetTotalVtxCount(_handle);

    public int TotalIdxCount => Native.DrawDataGetTotalIdxCount(_handle);

    public int CmdListCount => Native.DrawDataGetCmdListCount(_handle);

    public int TextureCount => Native.DrawDataGetTextureCount(_handle);

    public Vec2 DisplayPos
    {
        get
        {
            Native.DrawDataGetDisplayPos(_handle, out var x, out var y);
            return new Vec2(x, y);
        }
    }

    public Vec2 DisplaySize
    {
        get
        {
            Native.DrawDataGetDisplaySize(_handle, out var x, out var y);
            return new Vec2(x, y);
        }
    }

    public Vec2 FramebufferScale
    {
        get
        {
            Native.DrawDataGetFramebufferScale(_handle, out var x, out var y);
            return new Vec2(x, y);
        }
    }

    public ImDrawList GetCmdList(int index) => new(Native.DrawDataGetCmdList(_handle, index));

    public ImTextureData GetTexture(int index) => new(Native.DrawDataGetTexture(_handle, index));
}

/// <summary>Vertex is <c>float2 pos, float2 uv, u32 col</c>. The stride is the same on every RID.</summary>
public static class ImDrawVert
{
    public static int Size => Native.DrawVertStride();
}

/// <summary>Index is a 16-bit unsigned integer unless <c>ImDrawIdx</c> was redefined, which this package does not do.</summary>
public static class ImDrawIdx
{
    public static int Size => Native.DrawIdxStride();
}

public readonly partial struct ImDrawList
{
    private readonly nint _handle;

    internal ImDrawList(nint handle) => _handle = handle;

    public nint Handle => _handle;

    public bool IsNull => _handle == 0;

    public int CmdCount => Native.DrawListGetCmdCount(_handle);

    public int VtxCount => Native.DrawListGetVtxCount(_handle);

    public int IdxCount => Native.DrawListGetIdxCount(_handle);

    public ImDrawBuffer VtxBuffer
    {
        get
        {
            Native.DrawListGetVtxBuffer(_handle, out var data, out var count, out var stride);
            return new ImDrawBuffer(data, count, stride);
        }
    }

    public ImDrawBuffer IdxBuffer
    {
        get
        {
            Native.DrawListGetIdxBuffer(_handle, out var data, out var count, out var stride);
            return new ImDrawBuffer(data, count, stride);
        }
    }

    public ImDrawCmd GetCmd(int index) => new(_handle, index);
}

/// <summary>Pointer to a tightly packed vertex or index buffer. Valid until the next <c>NewFrame</c>.</summary>
public readonly struct ImDrawBuffer
{
    public ImDrawBuffer(nint data, int count, int stride)
    {
        Data = data;
        Count = count;
        Stride = stride;
    }

    public nint Data { get; }

    public int Count { get; }

    public int Stride { get; }

    public int SizeInBytes => Count * Stride;
}

public readonly struct ImDrawCmd
{
    private readonly nint _list;
    private readonly int _index;

    internal ImDrawCmd(nint list, int index)
    {
        _list = list;
        _index = index;
    }

    public Vec4 ClipRect
    {
        get
        {
            Native.DrawCmdGetClipRect(_list, _index, out var x1, out var y1, out var x2, out var y2);
            return new Vec4(x1, y1, x2, y2);
        }
    }

    public ulong TexID => Native.DrawCmdGetTexId(_list, _index);

    public uint VtxOffset => Native.DrawCmdGetVtxOffset(_list, _index);

    public uint IdxOffset => Native.DrawCmdGetIdxOffset(_list, _index);

    public uint ElemCount => Native.DrawCmdGetElemCount(_list, _index);

    public bool HasUserCallback => Native.DrawCmdHasUserCallback(_list, _index) != 0;

    public bool IsResetRenderState => Native.DrawCmdIsResetRenderState(_list, _index) != 0;

    public void InvokeUserCallback() => Native.DrawCmdInvokeUserCallback(_list, _index);
}
