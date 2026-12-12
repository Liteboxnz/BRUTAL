using Brutal.Numerics;

namespace Brutal.ImGuiApi;

public readonly partial struct ImDrawList
{
    public void AddLine(Vec2 a, Vec2 b, uint color, float thickness = 1f) =>
        Native.DrawListAddLine(_handle, a.X, a.Y, b.X, b.Y, color, thickness);

    public void AddRect(Vec2 min, Vec2 max, uint color, float rounding = 0f, ImDrawFlags flags = ImDrawFlags.None, float thickness = 1f) =>
        Native.DrawListAddRect(_handle, min.X, min.Y, max.X, max.Y, color, rounding, (int)flags, thickness);

    public void AddRectFilled(Vec2 min, Vec2 max, uint color, float rounding = 0f, ImDrawFlags flags = ImDrawFlags.None) =>
        Native.DrawListAddRectFilled(_handle, min.X, min.Y, max.X, max.Y, color, rounding, (int)flags);

    public unsafe void AddText(Vec2 pos, uint color, ReadOnlySpan<byte> text)
    {
        var buffer = stackalloc byte[text.Length + 1];
        Utf8.Terminate(text, new Span<byte>(buffer, text.Length + 1));
        Native.DrawListAddText(_handle, pos.X, pos.Y, color, (nint)buffer, 0);
    }

    public void AddText(Vec2 pos, uint color, string text)
    {
        var bytes = System.Text.Encoding.UTF8.GetBytes(text);
        AddText(pos, color, bytes);
    }

    public void AddCircle(Vec2 center, float radius, uint color, int segments = 0, float thickness = 1f) =>
        Native.DrawListAddCircle(_handle, center.X, center.Y, radius, color, segments, thickness);

    public void AddCircleFilled(Vec2 center, float radius, uint color, int segments = 0) =>
        Native.DrawListAddCircleFilled(_handle, center.X, center.Y, radius, color, segments);

    public void AddTriangleFilled(Vec2 a, Vec2 b, Vec2 c, uint color) =>
        Native.DrawListAddTriangleFilled(_handle, a.X, a.Y, b.X, b.Y, c.X, c.Y, color);

    public unsafe void AddPolyline(ReadOnlySpan<Vec2> points, uint color, ImDrawFlags flags, float thickness)
    {
        if (points.IsEmpty)
            return;
        var flat = stackalloc float[points.Length * 2];
        for (var i = 0; i < points.Length; i++)
        {
            flat[i * 2] = points[i].X;
            flat[i * 2 + 1] = points[i].Y;
        }

        Native.DrawListAddPolyline(_handle, (nint)flat, points.Length, color, (int)flags, thickness);
    }

    public unsafe void AddConvexPolyFilled(ReadOnlySpan<Vec2> points, uint color)
    {
        if (points.IsEmpty)
            return;
        var flat = stackalloc float[points.Length * 2];
        for (var i = 0; i < points.Length; i++)
        {
            flat[i * 2] = points[i].X;
            flat[i * 2 + 1] = points[i].Y;
        }

        Native.DrawListAddConvexPolyFilled(_handle, (nint)flat, points.Length, color);
    }

    public void AddImage(ulong textureId, Vec2 min, Vec2 max, Vec2 uv0, Vec2 uv1, uint color) =>
        Native.DrawListAddImage(_handle, textureId, min.X, min.Y, max.X, max.Y, uv0.X, uv0.Y, uv1.X, uv1.Y, color);

    public void PushClipRect(Vec2 min, Vec2 max, bool intersect) =>
        Native.DrawListPushClipRect(_handle, min.X, min.Y, max.X, max.Y, intersect ? 1 : 0);

    public void PopClipRect() => Native.DrawListPopClipRect(_handle);

    public void PathArcTo(Vec2 center, float radius, float aMin, float aMax, int segments) =>
        Native.DrawListPathArcTo(_handle, center.X, center.Y, radius, aMin, aMax, segments);

    public void PathStroke(uint color, ImDrawFlags flags, float thickness) =>
        Native.DrawListPathStroke(_handle, color, (int)flags, thickness);

    public void ChannelsSplit(int count) => Native.DrawListChannelsSplit(_handle, count);

    public void ChannelsSetCurrent(int channel) => Native.DrawListChannelsSetCurrent(_handle, channel);

    public void ChannelsMerge() => Native.DrawListChannelsMerge(_handle);

    public int ChannelCount => Native.DrawListGetChannelCount(_handle);

    public void GrowChannels(int count) => Native.DrawListGrowChannels(_handle, count);

    public void SwapChannels(int lhs, int rhs) => Native.DrawListSwapChannels(_handle, lhs, rhs);

    public nint OwnerWindow => Native.DrawListGetOwnerWindow(_handle);

    public void AddQuad(Vec2 a, Vec2 b, Vec2 c, Vec2 d, uint color, float thickness = 1f) =>
        Native.DrawListAddQuad(_handle, a.X, a.Y, b.X, b.Y, c.X, c.Y, d.X, d.Y, color, thickness);

    public void AddQuadFilled(Vec2 a, Vec2 b, Vec2 c, Vec2 d, uint color) =>
        Native.DrawListAddQuadFilled(_handle, a.X, a.Y, b.X, b.Y, c.X, c.Y, d.X, d.Y, color);

    public void AddTriangle(Vec2 a, Vec2 b, Vec2 c, uint color, float thickness = 1f) =>
        Native.DrawListAddTriangle(_handle, a.X, a.Y, b.X, b.Y, c.X, c.Y, color, thickness);

    public void AddBezierCubic(Vec2 p1, Vec2 p2, Vec2 p3, Vec2 p4, uint color, float thickness, int numSegments = 0) =>
        Native.DrawListAddBezierCubic(_handle, p1.X, p1.Y, p2.X, p2.Y, p3.X, p3.Y, p4.X, p4.Y, color, thickness, numSegments);

    public void AddRectFilledMultiColor(Vec2 min, Vec2 max, uint upperLeft, uint upperRight, uint lowerRight, uint lowerLeft) =>
        Native.DrawListAddRectFilledMultiColor(_handle, min.X, min.Y, max.X, max.Y, upperLeft, upperRight, lowerRight, lowerLeft);

    public unsafe void AddImage(ImTextureRef texture, in float2 min, in float2 max, in float2? uv0, in float2? uv1, ImColor8? tint)
    {
        var uvMin = uv0 ?? new float2(0f, 0f);
        var uvMax = uv1 ?? new float2(1f, 1f);
        var color = tint ?? new ImColor8(255, 255, 255, 255);
        Native.DrawListAddImage(_handle, texture.TextureId, min.X, min.Y, max.X, max.Y, uvMin.X, uvMin.Y, uvMax.X, uvMax.Y, color);
    }

    public unsafe void AddImageQuad(ImTextureRef texture, in float2 a, in float2 b, in float2 c, in float2 d, in float2? uv0, in float2? uv1, in float2? uv2, in float2? uv3, ImColor8? tint)
    {
        var u0 = uv0 ?? new float2(0f, 0f);
        var u1 = uv1 ?? new float2(1f, 0f);
        var u2 = uv2 ?? new float2(1f, 1f);
        var u3 = uv3 ?? new float2(0f, 1f);
        var pos = stackalloc float[8] { a.X, a.Y, b.X, b.Y, c.X, c.Y, d.X, d.Y };
        var uv = stackalloc float[8] { u0.X, u0.Y, u1.X, u1.Y, u2.X, u2.Y, u3.X, u3.Y };
        var color = tint ?? new ImColor8(255, 255, 255, 255);
        Native.DrawListAddImageQuad(_handle, texture.TextureId, (nint)pos, (nint)uv, color);
    }

    public unsafe void AddText(ImFontPtr font, float fontSize, Vec2 pos, uint color, string text, float wrapWidth, in float4? clip)
    {
        var bytes = System.Text.Encoding.UTF8.GetBytes(text + "\0");
        fixed (byte* buffer = bytes)
        {
            if (clip is float4 rect)
            {
                var clipRect = stackalloc float[4] { rect.X, rect.Y, rect.Z, rect.W };
                Native.DrawListAddTextFont(_handle, font.Handle, fontSize, pos.X, pos.Y, color, (nint)buffer, wrapWidth, (nint)clipRect);
            }
            else
            {
                Native.DrawListAddTextFont(_handle, font.Handle, fontSize, pos.X, pos.Y, color, (nint)buffer, wrapWidth, 0);
            }
        }
    }
}
