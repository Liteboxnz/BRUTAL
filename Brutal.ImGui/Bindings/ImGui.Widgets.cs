using System.Text;
using Brutal.Numerics;

namespace Brutal.ImGuiApi;

public static partial class ImGui
{
    public static void StyleColorsDark() => Native.StyleColorsDark();

    public static ImGuiStylePtr GetStyle() => default;

    public static void PushStyleColor(ImGuiCol idx, float4 color) =>
        PushStyleColor(idx, Native.ColorConvertFloat4ToU32(color.X, color.Y, color.Z, color.W));

    public static uint GetColorU32(ImGuiCol idx, float alphaMul = 1f) => Native.GetColorU32Col((int)idx, alphaMul);

    public static uint GetColorU32(float4 color) => Native.GetColorU32Vec4(color.X, color.Y, color.Z, color.W);

    public static float2 CalcTextSize(ReadOnlySpan<byte> text)
    {
        var buffer = WidgetUtf8.Terminate(text);
        unsafe
        {
            fixed (byte* pointer = buffer)
            {
                Native.CalcTextSize((nint)pointer, out var x, out var y);
                return new float2(x, y);
            }
        }
    }

    public static float2 CalcTextSize(string text) => CalcTextSize(Encoding.UTF8.GetBytes(text));

    public static void TextDisabled(ReadOnlySpan<byte> text) => Call(text, Native.TextDisabled);

    public static void TextDisabled(string text) => TextDisabled(Encoding.UTF8.GetBytes(text));

    public static void TextWrapped(ReadOnlySpan<byte> text) => Call(text, Native.TextWrapped);

    public static void TextWrapped(string text) => TextWrapped(Encoding.UTF8.GetBytes(text));

    public static void LabelText(ReadOnlySpan<byte> label, ReadOnlySpan<byte> text)
    {
        var labelBuffer = WidgetUtf8.Terminate(label);
        var textBuffer = WidgetUtf8.Terminate(text);
        unsafe
        {
            fixed (byte* labelPointer = labelBuffer)
            fixed (byte* textPointer = textBuffer)
                Native.LabelText((nint)labelPointer, (nint)textPointer);
        }
    }

    public static void LabelText(string label, string text) =>
        LabelText(Encoding.UTF8.GetBytes(label), Encoding.UTF8.GetBytes(text));

    public static void Separator() => Native.Separator();

    public static void Spacing() => Native.Spacing();

    public static void Dummy(Vec2 size) => Native.Dummy(size.X, size.Y);

    public static float GetFrameHeight() => Native.GetFrameHeight();

    public static float GetFrameHeightWithSpacing() => Native.GetFrameHeightWithSpacing();

    public static float GetCursorPosX() => Native.GetCursorPosX();

    public static void SetCursorPosX(float x) => Native.SetCursorPosX(x);

    public static float GetWindowWidth() => Native.GetWindowWidth();

    public static void SetWindowFocus(ReadOnlySpan<byte> name) => Call(name, Native.SetWindowFocus);

    public static void SetItemTooltip(ReadOnlySpan<byte> text) => Call(text, Native.SetItemTooltip);

    public static void SetItemTooltip(string text) => SetItemTooltip(Encoding.UTF8.GetBytes(text));

    public static void SetNextWindowViewport(uint viewportId) => Native.SetNextWindowViewport(viewportId);

    public static bool IsItemHovered(ImGuiHoveredFlags flags = ImGuiHoveredFlags.None) => Native.IsItemHovered((int)flags) != 0;

    public static bool IsItemClicked(ImGuiMouseButton button = ImGuiMouseButton.Left) => Native.IsItemClicked((int)button) != 0;

    public static bool IsItemDeactivatedAfterEdit() => Native.IsItemDeactivatedAfterEdit() != 0;

    public static bool IsItemToggledOpen() => Native.IsItemToggledOpen() != 0;

    public static bool IsKeyDown(ImGuiKey key) => Native.IsKeyDown((int)key) != 0;

    public static bool IsMouseDoubleClicked(ImGuiMouseButton button) => Native.IsMouseDoubleClicked((int)button) != 0;

    public static void SetMouseCursor(ImGuiMouseCursor cursor) => Native.SetMouseCursor((int)cursor);

    public static bool BeginMenuBar() => Native.BeginMenuBar() != 0;

    public static void EndMenuBar() => Native.EndMenuBar();

    public static bool BeginMenu(ReadOnlySpan<byte> label, bool enabled = true) =>
        Call(label, pointer => Native.BeginMenu(pointer, enabled ? 1 : 0) != 0);

    public static bool BeginMenu(string label, bool enabled = true) => BeginMenu(Encoding.UTF8.GetBytes(label), enabled);

    public static void EndMenu() => Native.EndMenu();

    public static bool MenuItem(ReadOnlySpan<byte> label) => MenuItem(label, default, false, true);

    public static bool MenuItem(ReadOnlySpan<byte> label, ReadOnlySpan<byte> shortcut) => MenuItem(label, shortcut, false, true);

    public static bool MenuItem(ReadOnlySpan<byte> label, ReadOnlySpan<byte> shortcut, bool selected, bool enabled)
    {
        var labelBuffer = WidgetUtf8.Terminate(label);
        var shortcutBuffer = shortcut.IsEmpty ? null : WidgetUtf8.Terminate(shortcut);
        unsafe
        {
            fixed (byte* labelPointer = labelBuffer)
            fixed (byte* shortcutPointer = shortcutBuffer)
                return Native.MenuItem((nint)labelPointer, shortcutBuffer is null ? 0 : (nint)shortcutPointer, selected ? 1 : 0, enabled ? 1 : 0) != 0;
        }
    }

    public static void BeginDisabled(bool disabled = true) => Native.BeginDisabled(disabled ? 1 : 0);

    public static void EndDisabled() => Native.EndDisabled();

    public static void OpenPopup(ReadOnlySpan<byte> id) => Call(id, pointer => Native.OpenPopup(pointer, 0));

    public static bool BeginPopup(ReadOnlySpan<byte> id) => Call(id, pointer => Native.BeginPopup(pointer, 0) != 0);

    public static bool BeginPopupContextItem() => Native.BeginPopupContextItem(0, 1) != 0;

    public static void EndPopup() => Native.EndPopup();

    public static unsafe bool Checkbox(ReadOnlySpan<byte> label, ref bool value)
    {
        var buffer = WidgetUtf8.Terminate(label);
        byte flag = value ? (byte)1 : (byte)0;
        fixed (byte* pointer = buffer)
        {
            var changed = Native.Checkbox((nint)pointer, ref flag) != 0;
            value = flag != 0;
            return changed;
        }
    }

    public static bool Checkbox(string label, ref bool value) => Checkbox(Encoding.UTF8.GetBytes(label), ref value);

    public static bool Selectable(ReadOnlySpan<byte> label, bool selected = false, ImGuiSelectableFlags flags = ImGuiSelectableFlags.None) =>
        Call(label, pointer => Native.Selectable(pointer, selected ? 1 : 0, (int)flags, 0f, 0f) != 0);

    public static bool Selectable(string label, bool selected = false, ImGuiSelectableFlags flags = ImGuiSelectableFlags.None) =>
        Selectable(Encoding.UTF8.GetBytes(label), selected, flags);

    public static unsafe bool DragFloat(ReadOnlySpan<byte> label, ref float value, float speed = 1f, float min = 0f, float max = 0f, ReadOnlySpan<byte> format = default)
    {
        var labelBuffer = WidgetUtf8.Terminate(label);
        var formatBuffer = format.IsEmpty ? null : WidgetUtf8.Terminate(format);
        fixed (byte* labelPointer = labelBuffer)
        fixed (byte* formatPointer = formatBuffer)
            return Native.DragFloat((nint)labelPointer, ref value, speed, min, max, formatBuffer is null ? 0 : (nint)formatPointer) != 0;
    }

    public static bool DragFloat(string label, ref float value, float speed = 1f, float min = 0f, float max = 0f) =>
        DragFloat(Encoding.UTF8.GetBytes(label), ref value, speed, min, max);

    public static unsafe bool DragFloat2(ReadOnlySpan<byte> label, ref float2 value, float speed = 1f, float min = 0f, float max = 0f)
    {
        fixed (float2* data = &value)
            return DragComponents(label, (nint)data, 2, speed, min, max);
    }

    public static bool DragFloat2(string label, ref float2 value, float speed = 1f, float min = 0f, float max = 0f) =>
        DragFloat2(Encoding.UTF8.GetBytes(label), ref value, speed, min, max);

    public static unsafe bool DragFloat3(ReadOnlySpan<byte> label, ref float3 value, float speed = 1f, float min = 0f, float max = 0f)
    {
        fixed (float3* data = &value)
            return DragComponents(label, (nint)data, 3, speed, min, max);
    }

    public static bool DragFloat3(string label, ref float3 value, float speed = 1f, float min = 0f, float max = 0f) =>
        DragFloat3(Encoding.UTF8.GetBytes(label), ref value, speed, min, max);

    public static unsafe bool DragFloat4(ReadOnlySpan<byte> label, ref float4 value, float speed = 1f, float min = 0f, float max = 0f)
    {
        fixed (float4* data = &value)
            return DragComponents(label, (nint)data, 4, speed, min, max);
    }

    public static bool DragFloat4(string label, ref float4 value, float speed = 1f, float min = 0f, float max = 0f) =>
        DragFloat4(Encoding.UTF8.GetBytes(label), ref value, speed, min, max);

    public static unsafe bool DragInt(ReadOnlySpan<byte> label, ref int value, float speed = 1f, int min = 0, int max = 0)
    {
        var buffer = WidgetUtf8.Terminate(label);
        fixed (byte* pointer = buffer)
            return Native.DragInt((nint)pointer, ref value, speed, min, max) != 0;
    }

    public static bool DragInt(string label, ref int value, float speed = 1f, int min = 0, int max = 0) =>
        DragInt(Encoding.UTF8.GetBytes(label), ref value, speed, min, max);

    public static unsafe bool ColorEdit3(ReadOnlySpan<byte> label, ref float3 value)
    {
        var buffer = WidgetUtf8.Terminate(label);
        fixed (byte* pointer = buffer)
        fixed (float3* data = &value)
            return Native.ColorEdit3((nint)pointer, (nint)data) != 0;
    }

    public static bool ColorEdit3(string label, ref float3 value) => ColorEdit3(Encoding.UTF8.GetBytes(label), ref value);

    public static unsafe bool ColorEdit4(ReadOnlySpan<byte> label, ref float4 value)
    {
        var buffer = WidgetUtf8.Terminate(label);
        fixed (byte* pointer = buffer)
        fixed (float4* data = &value)
            return Native.ColorEdit4((nint)pointer, (nint)data) != 0;
    }

    public static bool ColorEdit4(string label, ref float4 value) => ColorEdit4(Encoding.UTF8.GetBytes(label), ref value);

    public static bool Combo(string label, ref int current, ReadOnlySpan<byte> items) =>
        Combo(Encoding.UTF8.GetBytes(label), ref current, items);

    public static unsafe bool Combo(ReadOnlySpan<byte> label, ref int current, ReadOnlySpan<byte> items)
    {
        var labelBuffer = WidgetUtf8.Terminate(label);
        var itemBuffer = WidgetUtf8.Terminate(items);
        fixed (byte* labelPointer = labelBuffer)
        fixed (byte* itemPointer = itemBuffer)
            return Native.Combo((nint)labelPointer, ref current, (nint)itemPointer) != 0;
    }

    public static unsafe bool BeginCombo(ReadOnlySpan<byte> label, string preview)
    {
        var labelBuffer = WidgetUtf8.Terminate(label);
        var previewBuffer = Encoding.UTF8.GetBytes(preview + "\0");
        fixed (byte* labelPointer = labelBuffer)
        fixed (byte* previewPointer = previewBuffer)
            return Native.BeginCombo((nint)labelPointer, (nint)previewPointer, 0) != 0;
    }

    public static bool BeginCombo(string label, string preview) => BeginCombo(Encoding.UTF8.GetBytes(label), preview);

    public static void EndCombo() => Native.EndCombo();

    public static unsafe bool InputTextMultiline(ReadOnlySpan<byte> label, Span<byte> buffer, in float2? size)
    {
        if (buffer.Length == 0)
            return false;
        var labelBuffer = WidgetUtf8.Terminate(label);
        var box = size ?? default;
        fixed (byte* labelPointer = labelBuffer)
        fixed (byte* text = buffer)
            return Native.InputTextMultiline((nint)labelPointer, (nint)text, buffer.Length, box.X, box.Y) != 0;
    }

    public static bool InvisibleButton(ReadOnlySpan<byte> id, Vec2 size) =>
        Call(id, pointer => Native.InvisibleButton(pointer, size.X, size.Y) != 0);

    public static void PushFont(ImFontPtr font, float size) => Native.PushFont(font.Handle, size);

    public static void PopFont() => Native.PopFont();

    public static ImFontPtr GetFont() => new(Native.GetFont());

    public static float GetFontSize() => Native.GetFontSize();

    public static void PushItemWidth(float width) => Native.PushItemWidth(width);

    public static void PopItemWidth() => Native.PopItemWidth();

    public static void PushTextWrapPos(float wrapLocalPosX = 0f) => Native.PushTextWrapPos(wrapLocalPosX);

    public static void PopTextWrapPos() => Native.PopTextWrapPos();

    public static void SetItemDefaultFocus() => Native.SetItemDefaultFocus();

    public static void SetNextItemOpen(bool isOpen, ImGuiCond cond = ImGuiCond.None) => Native.SetNextItemOpen(isOpen ? 1 : 0, (int)cond);

    public static void Image(ImTextureRef texture, Vec2 size) =>
        Native.ImageTexture(texture.TextureId, size.X, size.Y, 0f, 0f, 1f, 1f);

    public static void ImageWithBg(ImTextureRef texture, in float2 size, in float2? uv0, in float2? uv1, in float4? background, in float4? tint)
    {
        var uvMin = uv0 ?? new float2(0f, 0f);
        var uvMax = uv1 ?? new float2(1f, 1f);
        var bg = background ?? default;
        var color = tint ?? new float4(1f, 1f, 1f, 1f);
        Native.ImageWithBg(texture.TextureId, size.X, size.Y, uvMin.X, uvMin.Y, uvMax.X, uvMax.Y, bg.X, bg.Y, bg.Z, bg.W, color.X, color.Y, color.Z, color.W);
    }

    public static void TableSetupScrollFreeze(int columns, int rows) => Native.TableSetupScrollFreeze(columns, rows);

    public static bool BeginDragDropSource(ImGuiDragDropFlags flags = ImGuiDragDropFlags.None) => Native.BeginDragDropSource((int)flags) != 0;

    public static unsafe bool SetDragDropPayload(string type, nint data, nuint size, ImGuiCond cond = ImGuiCond.None)
    {
        _ = cond;
        var buffer = Encoding.UTF8.GetBytes(type + "\0");
        fixed (byte* pointer = buffer)
            return Native.SetDragDropPayload((nint)pointer, data, (int)size) != 0;
    }

    public static void EndDragDropSource() => Native.EndDragDropSource();

    public static bool BeginDragDropTarget() => Native.BeginDragDropTarget() != 0;

    public static unsafe ImGuiPayloadPtr AcceptDragDropPayload(ReadOnlySpan<byte> type, ImGuiDragDropFlags flags = ImGuiDragDropFlags.None)
    {
        var buffer = WidgetUtf8.Terminate(type);
        fixed (byte* pointer = buffer)
            return new ImGuiPayloadPtr(Native.AcceptDragDropPayload((nint)pointer, (int)flags));
    }

    public static ImGuiPayloadPtr AcceptDragDropPayload(string type, ImGuiDragDropFlags flags = ImGuiDragDropFlags.None) =>
        AcceptDragDropPayload(Encoding.UTF8.GetBytes(type), flags);

    public static ImGuiPayloadPtr GetDragDropPayload() => new(Native.GetDragDropPayload());

    public static void EndDragDropTarget() => Native.EndDragDropTarget();

    static unsafe bool DragComponents(ReadOnlySpan<byte> label, nint data, int components, float speed, float min, float max)
    {
        var buffer = WidgetUtf8.Terminate(label);
        fixed (byte* pointer = buffer)
            return Native.DragFloatN((nint)pointer, data, components, speed, min, max, 0) != 0;
    }

    static unsafe void Call(ReadOnlySpan<byte> text, Action<nint> call)
    {
        var buffer = WidgetUtf8.Terminate(text);
        fixed (byte* pointer = buffer)
            call((nint)pointer);
    }

    static unsafe bool Call(ReadOnlySpan<byte> text, Func<nint, bool> call)
    {
        var buffer = WidgetUtf8.Terminate(text);
        fixed (byte* pointer = buffer)
            return call((nint)pointer);
    }
}

static class WidgetUtf8
{
    public static byte[] Terminate(ReadOnlySpan<byte> text)
    {
        var buffer = new byte[text.Length + 1];
        text.CopyTo(buffer);
        return buffer;
    }
}
