using Brutal.Numerics;

namespace Brutal.ImGuiApi;

/// <summary>Packed Dear ImGui color. The editor casts <see cref="ImGui.GetColorU32(float4)"/> to this.</summary>
public readonly struct ImColor8
{
    public uint Value { get; }

    public ImColor8(byte r, byte g, byte b, byte a) =>
        Value = r | ((uint)g << 8) | ((uint)b << 16) | ((uint)a << 24);

    ImColor8(uint value) => Value = value;

    public static explicit operator ImColor8(uint value) => new(value);

    public static implicit operator uint(ImColor8 color) => color.Value;
}

public readonly struct ImTextureID
{
    public nint Value { get; }

    public ImTextureID(nint value) => Value = value;
}

public struct ImTextureRef
{
    public ImTextureID _TexID;

    public ulong TextureId => unchecked((ulong)_TexID.Value);
}

public readonly struct ImFontConfig;

public readonly struct ImGuiID
{
    public uint Value { get; }

    public ImGuiID(uint value) => Value = value;

    public static implicit operator ImGuiID(uint value) => new(value);

    public static implicit operator uint(ImGuiID id) => id.Value;
}

public readonly struct ImFontPtr
{
    public nint Handle { get; }

    public ImFontPtr(nint handle) => Handle = handle;

    public static implicit operator ImFontPtr(ImFont font) => new(font.Handle);

    public bool IsNull() => Handle == 0;

    public string GetDebugName() => Handle == 0 ? string.Empty : ImGui.FromUtf8(Native.FontGetDebugName(Handle));
}

public readonly struct ImGuiPayloadPtr
{
    readonly nint _handle;

    public ImGuiPayloadPtr(nint handle) => _handle = handle;

    public bool IsNull() => _handle == 0;

    public bool IsDelivery() => Native.PayloadIsDelivery(_handle) != 0;

    public int DataSize => Native.PayloadGetDataSize(_handle);

    public nint Data => Native.PayloadGetData(_handle);

    public unsafe bool IsDataType(ReadOnlySpan<byte> type)
    {
        var buffer = stackalloc byte[type.Length + 1];
        Utf8.Terminate(type, new Span<byte>(buffer, type.Length + 1));
        return Native.PayloadIsDataType(_handle, (nint)buffer) != 0;
    }

    public bool IsDataType(string type) => IsDataType(System.Text.Encoding.UTF8.GetBytes(type));
}

/// <summary>
/// The editor names the draw list with the Ahwoo pointer suffix. This is the same list.
/// </summary>
public readonly struct ImDrawListPtr
{
    readonly ImDrawList _list;

    public ImDrawListPtr(ImDrawList list) => _list = list;

    public static implicit operator ImDrawListPtr(ImDrawList list) => new(list);

    public void AddLine(Vec2 a, Vec2 b, uint color, float thickness = 1f) => _list.AddLine(a, b, color, thickness);

    public void AddRect(Vec2 min, Vec2 max, uint color, float rounding = 0f, ImDrawFlags flags = ImDrawFlags.None, float thickness = 1f) =>
        _list.AddRect(min, max, color, rounding, flags, thickness);

    public void AddRectFilled(Vec2 min, Vec2 max, uint color, float rounding = 0f, ImDrawFlags flags = ImDrawFlags.None) =>
        _list.AddRectFilled(min, max, color, rounding, flags);

    public void AddRectFilledMultiColor(Vec2 min, Vec2 max, uint upperLeft, uint upperRight, uint lowerRight, uint lowerLeft) =>
        _list.AddRectFilledMultiColor(min, max, upperLeft, upperRight, lowerRight, lowerLeft);

    public void AddText(Vec2 pos, uint color, string text) => _list.AddText(pos, color, text);

    public void AddText(ImFontPtr font, float fontSize, Vec2 pos, uint color, string text, float wrapWidth, in float4? clip) =>
        _list.AddText(font, fontSize, pos, color, text, wrapWidth, in clip);

    public void AddCircle(Vec2 center, float radius, uint color, int segments = 0, float thickness = 1f) =>
        _list.AddCircle(center, radius, color, segments, thickness);

    public void AddCircleFilled(Vec2 center, float radius, uint color, int segments = 0) =>
        _list.AddCircleFilled(center, radius, color, segments);

    public void AddTriangleFilled(Vec2 a, Vec2 b, Vec2 c, uint color) => _list.AddTriangleFilled(a, b, c, color);

    public void PathArcTo(Vec2 center, float radius, float aMin, float aMax, int segments) =>
        _list.PathArcTo(center, radius, aMin, aMax, segments);

    public void PathStroke(uint color, ImDrawFlags flags, float thickness) => _list.PathStroke(color, flags, thickness);

    public void PushClipRect(Vec2 min, Vec2 max, bool intersect) => _list.PushClipRect(min, max, intersect);

    public void PopClipRect() => _list.PopClipRect();

    public void AddImage(ImTextureRef texture, in float2 min, in float2 max, in float2? uv0, in float2? uv1, ImColor8? tint) =>
        _list.AddImage(texture, in min, in max, in uv0, in uv1, tint);

    public void AddImageQuad(ImTextureRef texture, in float2 a, in float2 b, in float2 c, in float2 d, in float2? uv0, in float2? uv1, in float2? uv2, in float2? uv3, ImColor8? tint) =>
        _list.AddImageQuad(texture, in a, in b, in c, in d, in uv0, in uv1, in uv2, in uv3, tint);
}

public struct ImGuiStylePtr
{
    public float WindowRounding
    {
        get => Native.StyleGetFloat(0);
        set => Native.StyleSetFloat(0, value);
    }

    public float ChildRounding
    {
        get => Native.StyleGetFloat(1);
        set => Native.StyleSetFloat(1, value);
    }

    public float PopupRounding
    {
        get => Native.StyleGetFloat(2);
        set => Native.StyleSetFloat(2, value);
    }

    public float FrameRounding
    {
        get => Native.StyleGetFloat(3);
        set => Native.StyleSetFloat(3, value);
    }

    public float GrabRounding
    {
        get => Native.StyleGetFloat(4);
        set => Native.StyleSetFloat(4, value);
    }

    public float TabRounding
    {
        get => Native.StyleGetFloat(5);
        set => Native.StyleSetFloat(5, value);
    }

    public float ScrollbarRounding
    {
        get => Native.StyleGetFloat(6);
        set => Native.StyleSetFloat(6, value);
    }

    public float WindowBorderSize
    {
        get => Native.StyleGetFloat(7);
        set => Native.StyleSetFloat(7, value);
    }

    public float2 FramePadding
    {
        get
        {
            Native.StyleGetVec2(0, out var x, out var y);
            return new float2(x, y);
        }
        set => Native.StyleSetVec2(0, value.X, value.Y);
    }

    public float2 ItemSpacing
    {
        get
        {
            Native.StyleGetVec2(1, out var x, out var y);
            return new float2(x, y);
        }
        set => Native.StyleSetVec2(1, value.X, value.Y);
    }

    public StyleColors Colors => StyleColors.Shared;
}

public sealed class StyleColors
{
    public static readonly StyleColors Shared = new();

    public float4 this[int index]
    {
        get
        {
            Native.StyleGetColor(index, out var r, out var g, out var b, out var a);
            return new float4(r, g, b, a);
        }
        set => Native.StyleSetColor(index, value.X, value.Y, value.Z, value.W);
    }
}
