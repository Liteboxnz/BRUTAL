using System.Text;
using Brutal.Numerics;

namespace Brutal.ImGuiApi;

/// <summary>
/// Dear ImGui entry points. Labels are UTF-8. A <c>u8</c> literal is accepted and terminated here.
/// </summary>
public static partial class ImGui
{
    public static nint CreateContext(nint sharedFontAtlas = 0) => Native.CreateContext(sharedFontAtlas);

    public static void DestroyContext(nint context = 0) => Native.DestroyContext(context);

    public static nint GetCurrentContext() => Native.GetCurrentContext();

    public static void SetCurrentContext(nint context) => Native.SetCurrentContext(context);

    public static ImGuiIO GetIO() => new(Native.GetIO());

    public static string GetVersion()
    {
        var pointer = Native.GetVersion();
        return pointer == 0 ? string.Empty : FromUtf8(pointer);
    }

    public static void NewFrame() => Native.NewFrame();

    public static void EndFrame() => Native.EndFrame();

    public static void Render() => Native.Render();

    public static ImDrawData GetDrawData() => new(Native.GetDrawData());

    public static void SetNextWindowSize(Vec2 size, ImGuiCond cond = ImGuiCond.None) =>
        Native.SetNextWindowSize(size.X, size.Y, (int)cond);

    public static void SetNextWindowPos(Vec2 pos, ImGuiCond cond = ImGuiCond.None) =>
        Native.SetNextWindowPos(pos.X, pos.Y, (int)cond);

    public static void PushStyleColor(ImGuiCol idx, uint color) => Native.PushStyleColor((int)idx, color);

    public static void PopStyleColor(int count = 1) => Native.PopStyleColor(count);

    public static void PushStyleVar(ImGuiStyleVar idx, float value) => Native.PushStyleVarFloat((int)idx, value);

    public static void PushStyleVar(ImGuiStyleVar idx, Vec2 value) => Native.PushStyleVarVec2((int)idx, value.X, value.Y);

    public static void PopStyleVar(int count = 1) => Native.PopStyleVar(count);

    public static unsafe bool BeginChild(ReadOnlySpan<byte> id, Vec2 size = default, ImGuiChildFlags childFlags = ImGuiChildFlags.None, ImGuiWindowFlags windowFlags = ImGuiWindowFlags.None)
    {
        var buffer = stackalloc byte[id.Length + 1];
        Utf8.Terminate(id, new Span<byte>(buffer, id.Length + 1));
        return Native.BeginChild((nint)buffer, size.X, size.Y, (int)childFlags, (int)windowFlags) != 0;
    }

    public static void EndChild() => Native.EndChild();

    public static void BeginGroup() => Native.BeginGroup();

    public static void EndGroup() => Native.EndGroup();

    public static void PushID(string id) => PushID(Encoding.UTF8.GetBytes(id));

    public static unsafe void PushID(ReadOnlySpan<byte> id)
    {
        var buffer = stackalloc byte[id.Length + 1];
        Utf8.Terminate(id, new Span<byte>(buffer, id.Length + 1));
        Native.PushIdStr((nint)buffer);
    }

    public static void PushID(int id) => Native.PushIdInt(id);

    public static void PopID() => Native.PopId();

    public static void SetCursorPos(Vec2 pos) => Native.SetCursorPos(pos.X, pos.Y);

    public static void SetCursorScreenPos(Vec2 pos) => Native.SetCursorScreenPos(pos.X, pos.Y);

    public static float2 GetWindowSize()
    {
        Native.GetWindowSize(out var x, out var y);
        return new float2(x, y);
    }

    public static float2 GetMousePos()
    {
        Native.GetMousePos(out var x, out var y);
        return new float2(x, y);
    }

    public static Vec2 GetItemRectMin()
    {
        Native.GetItemRectMin(out var x, out var y);
        return new Vec2(x, y);
    }

    public static Vec2 GetItemRectMax()
    {
        Native.GetItemRectMax(out var x, out var y);
        return new Vec2(x, y);
    }

    public static bool IsWindowHovered(ImGuiHoveredFlags flags = ImGuiHoveredFlags.None) => Native.IsWindowHovered((int)flags) != 0;

    public static bool IsWindowFocused(ImGuiFocusedFlags flags = ImGuiFocusedFlags.None) => Native.IsWindowFocused((int)flags) != 0;

    public static bool IsMouseClicked(ImGuiMouseButton button, bool repeat = false) => Native.IsMouseClicked((int)button, repeat ? 1 : 0) != 0;

    public static bool IsMouseReleased(ImGuiMouseButton button) => Native.IsMouseReleased((int)button) != 0;

    public static bool IsMouseDown(ImGuiMouseButton button) => Native.IsMouseDown((int)button) != 0;

    public static bool IsMouseDragging(ImGuiMouseButton button, float lockThreshold = -1f) => Native.IsMouseDragging((int)button, lockThreshold) != 0;

    public static bool IsMouseHoveringRect(Vec2 min, Vec2 max, bool clip = true) =>
        Native.IsMouseHoveringRect(min.X, min.Y, max.X, max.Y, clip ? 1 : 0) != 0;

    public static bool IsAnyItemHovered() => Native.IsAnyItemHovered() != 0;

    public static bool IsAnyItemActive() => Native.IsAnyItemActive() != 0;

    public static bool IsItemActive() => Native.IsItemActive() != 0;

    public static bool IsKeyPressed(ImGuiKey key, bool repeat = true) => Native.IsKeyPressed((int)key, repeat ? 1 : 0) != 0;

    public static void SetNextFrameWantCaptureMouse(bool want) => Native.SetNextFrameWantCaptureMouse(want ? 1 : 0);

    public static void SetNextItemWidth(float width) => Native.SetNextItemWidth(width);

    public static uint ColorConvertFloat4ToU32(float r, float g, float b, float a) => Native.ColorConvertFloat4ToU32(r, g, b, a);

    public static uint GetActiveId() => Native.GetActiveId();

    public static nint GetHoveredWindow() => Native.GetHoveredWindow();

    public static bool TryGetWindowInnerRect(nint window, out Vec2 min, out Vec2 max)
    {
        if (window == 0)
        {
            min = default;
            max = default;
            return false;
        }

        Native.WindowGetInnerRect(window, out var x1, out var y1, out var x2, out var y2);
        min = new Vec2(x1, y1);
        max = new Vec2(x2, y2);
        return true;
    }

    public static unsafe bool Begin(ReadOnlySpan<byte> name, ImGuiWindowFlags flags = ImGuiWindowFlags.None)
    {
        var buffer = stackalloc byte[name.Length + 1];
        Utf8.Terminate(name, new Span<byte>(buffer, name.Length + 1));
        return Native.Begin((nint)buffer, 0, (int)flags) != 0;
    }

    public static unsafe bool Begin(ReadOnlySpan<byte> name, ref bool open, ImGuiWindowFlags flags = ImGuiWindowFlags.None)
    {
        var buffer = stackalloc byte[name.Length + 1];
        Utf8.Terminate(name, new Span<byte>(buffer, name.Length + 1));
        byte openByte = open ? (byte)1 : (byte)0;
        var visible = Native.Begin((nint)buffer, (nint)(&openByte), (int)flags) != 0;
        open = openByte != 0;
        return visible;
    }

    public static void End() => Native.End();

    public static void Text(ReadOnlySpan<byte> text) => TextUnformatted(text);

    public static void Text(string text)
    {
        var bytes = Encoding.UTF8.GetBytes(text);
        Text(bytes);
    }

    public static unsafe void TextUnformatted(ReadOnlySpan<byte> text)
    {
        var buffer = stackalloc byte[text.Length + 1];
        Utf8.Terminate(text, new Span<byte>(buffer, text.Length + 1));
        Native.TextUnformatted((nint)buffer, 0);
    }

    public static bool Button(string label, Vec2 size = default) => Button(Encoding.UTF8.GetBytes(label), size);

    public static unsafe bool Button(ReadOnlySpan<byte> label, Vec2 size = default)
    {
        var buffer = stackalloc byte[label.Length + 1];
        Utf8.Terminate(label, new Span<byte>(buffer, label.Length + 1));
        return Native.Button((nint)buffer, size.X, size.Y) != 0;
    }

    public static void SameLine(float offsetFromStartX = 0f, float spacing = -1f) =>
        Native.SameLine(offsetFromStartX, spacing);

    public static bool SliderFloat(string label, ref float value, float min, float max) =>
        SliderFloat(Encoding.UTF8.GetBytes(label), ref value, min, max);

    public static unsafe bool SliderFloat(ReadOnlySpan<byte> label, ref float value, float min, float max)
    {
        var buffer = stackalloc byte[label.Length + 1];
        Utf8.Terminate(label, new Span<byte>(buffer, label.Length + 1));
        return Native.SliderFloat((nint)buffer, ref value, min, max) != 0;
    }

    /// <summary>
    /// <paramref name="buffer"/> is the widget storage, including the trailing 0. Dear ImGui writes into it.
    /// </summary>
    public static unsafe bool InputText(ReadOnlySpan<byte> label, Span<byte> buffer, ImGuiInputTextFlags flags = ImGuiInputTextFlags.None)
    {
        if (buffer.Length == 0)
            return false;
        var labelBuffer = stackalloc byte[label.Length + 1];
        Utf8.Terminate(label, new Span<byte>(labelBuffer, label.Length + 1));
        fixed (byte* text = buffer)
            return Native.InputText((nint)labelBuffer, (nint)text, buffer.Length, (int)flags) != 0;
    }

    public static bool InputText(ReadOnlySpan<byte> label, ref string text, int capacity = 256, ImGuiInputTextFlags flags = ImGuiInputTextFlags.None)
    {
        text ??= "";
        var bytes = Encoding.UTF8.GetBytes(text);
        if (capacity < bytes.Length + 1)
            capacity = bytes.Length + 1;
        var buffer = new byte[capacity];
        bytes.CopyTo(buffer, 0);
        var changed = InputText(label, buffer, flags);
        var end = Array.IndexOf(buffer, (byte)0);
        if (end < 0)
            end = buffer.Length;
        text = Encoding.UTF8.GetString(buffer, 0, end);
        return changed;
    }

    public static bool TreeNode(string label) => TreeNode(Encoding.UTF8.GetBytes(label));

    public static unsafe bool TreeNode(ReadOnlySpan<byte> label)
    {
        var buffer = stackalloc byte[label.Length + 1];
        Utf8.Terminate(label, new Span<byte>(buffer, label.Length + 1));
        return Native.TreeNode((nint)buffer) != 0;
    }

    public static bool TreeNodeEx(string label, ImGuiTreeNodeFlags flags) => TreeNodeEx(Encoding.UTF8.GetBytes(label), flags);

    public static unsafe bool TreeNodeEx(ReadOnlySpan<byte> label, ImGuiTreeNodeFlags flags)
    {
        var buffer = stackalloc byte[label.Length + 1];
        Utf8.Terminate(label, new Span<byte>(buffer, label.Length + 1));
        return Native.TreeNodeEx((nint)buffer, (int)flags) != 0;
    }

    public static void TreePop() => Native.TreePop();

    public static bool CollapsingHeader(string label, ImGuiTreeNodeFlags flags = ImGuiTreeNodeFlags.None) =>
        CollapsingHeader(Encoding.UTF8.GetBytes(label), flags);

    public static unsafe bool CollapsingHeader(ReadOnlySpan<byte> label, ImGuiTreeNodeFlags flags = ImGuiTreeNodeFlags.None)
    {
        var buffer = stackalloc byte[label.Length + 1];
        Utf8.Terminate(label, new Span<byte>(buffer, label.Length + 1));
        return Native.CollapsingHeader((nint)buffer, (int)flags) != 0;
    }

    public static bool BeginTable(ReadOnlySpan<byte> id, int columns, ImGuiTableFlags flags, float2? outerSize, float innerWidth) =>
        BeginTable(id, columns, flags, outerSize ?? default, innerWidth);

    public static unsafe bool BeginTable(ReadOnlySpan<byte> id, int columns, ImGuiTableFlags flags = ImGuiTableFlags.None, Vec2 outerSize = default, float innerWidth = 0f)
    {
        var buffer = stackalloc byte[id.Length + 1];
        Utf8.Terminate(id, new Span<byte>(buffer, id.Length + 1));
        return Native.BeginTable((nint)buffer, columns, (int)flags, outerSize.X, outerSize.Y, innerWidth) != 0;
    }

    public static void EndTable() => Native.EndTable();

    public static unsafe void TableSetupColumn(ReadOnlySpan<byte> label, ImGuiTableColumnFlags flags = ImGuiTableColumnFlags.None, float initWidthOrWeight = 0f)
    {
        var buffer = stackalloc byte[label.Length + 1];
        Utf8.Terminate(label, new Span<byte>(buffer, label.Length + 1));
        Native.TableSetupColumn((nint)buffer, (int)flags, initWidthOrWeight);
    }

    public static void TableHeadersRow() => Native.TableHeadersRow();

    public static void TableNextRow(float minRowHeight = 0f) => Native.TableNextRow(0, minRowHeight);

    public static bool TableNextColumn() => Native.TableNextColumn() != 0;

    public static void Image(ulong textureId, Vec2 size) =>
        Native.Image(textureId, size.X, size.Y, 0f, 0f, 1f, 1f);

    public static void Image(ulong textureId, Vec2 size, Vec2 uv0, Vec2 uv1) =>
        Native.Image(textureId, size.X, size.Y, uv0.X, uv0.Y, uv1.X, uv1.Y);

    public static unsafe void ShowDemoWindow(ref bool open)
    {
        byte openByte = open ? (byte)1 : (byte)0;
        Native.ShowDemoWindow((nint)(&openByte));
        open = openByte != 0;
    }

    public static void ShowDemoWindow() => Native.ShowDemoWindow(0);

    public static int PlatformTextureCount => Native.PlatformIoGetTextureCount();

    public static ImTextureData GetPlatformTexture(int index) => new(Native.PlatformIoGetTexture(index));

    public static unsafe uint GetID(ReadOnlySpan<byte> strId)
    {
        var buffer = stackalloc byte[strId.Length + 1];
        Utf8.Terminate(strId, new Span<byte>(buffer, strId.Length + 1));
        return Native.GetId((nint)buffer);
    }

    public static void DockSpace(uint dockspaceId, Vec2 size = default, ImGuiDockNodeFlags flags = ImGuiDockNodeFlags.None) =>
        Native.DockSpace(dockspaceId, size.X, size.Y, (int)flags);

    public static ImDrawList GetWindowDrawList() => new(Native.GetWindowDrawList());

    public static float2 GetContentRegionAvail()
    {
        Native.GetContentRegionAvail(out var x, out var y);
        return new float2(x, y);
    }

    public static float2 GetCursorScreenPos()
    {
        Native.GetCursorScreenPos(out var x, out var y);
        return new float2(x, y);
    }

    public static ImGuiViewport GetMainViewport() => new(Native.GetMainViewport());

    public static int GetMouseCursor() => Native.GetMouseCursor();

    public static int GetFrameCount() => Native.GetFrameCount();

    public static void DestroyPlatformWindows() => Native.DestroyPlatformWindows();

    public static void SetRendererRenderWindow(nint function) => Native.PlatformIoSetRendererRenderWindow(function);

    public static class Internal
    {
        public static void DockBuilderRemoveNode(uint nodeId) => Native.DockBuilderRemoveNode(nodeId);

        public static uint DockBuilderAddNode(uint nodeId, ImGuiDockNodeFlags flags = ImGuiDockNodeFlags.None) =>
            Native.DockBuilderAddNode(nodeId, (int)flags);

        public static void DockBuilderSetNodeSize(uint nodeId, Vec2 size) =>
            Native.DockBuilderSetNodeSize(nodeId, size.X, size.Y);

        public static uint DockBuilderSplitNode(uint nodeId, ImGuiDir direction, float sizeRatio, out uint idAtDir, out uint idOpposite) =>
            Native.DockBuilderSplitNode(nodeId, (int)direction, sizeRatio, out idAtDir, out idOpposite);

        public static uint DockBuilderSplitNode(ImGuiID nodeId, ImGuiDir direction, float sizeRatio, out ImGuiID idAtDir, out ImGuiID idOpposite)
        {
            var result = DockBuilderSplitNode((uint)nodeId, direction, sizeRatio, out uint atDir, out uint opposite);
            idAtDir = atDir;
            idOpposite = opposite;
            return result;
        }

        public static unsafe void DockBuilderDockWindow(ReadOnlySpan<byte> windowName, uint nodeId)
        {
            var buffer = stackalloc byte[windowName.Length + 1];
            Utf8.Terminate(windowName, new Span<byte>(buffer, windowName.Length + 1));
            Native.DockBuilderDockWindow((nint)buffer, nodeId);
        }

        public static void DockBuilderDockWindow(string windowName, uint nodeId)
        {
            var bytes = Encoding.UTF8.GetBytes(windowName);
            DockBuilderDockWindow(bytes, nodeId);
        }

        public static void DockBuilderFinish(uint nodeId) => Native.DockBuilderFinish(nodeId);

        public static unsafe uint GetIdWithSeed(ReadOnlySpan<byte> strId, uint seed)
        {
            var buffer = stackalloc byte[strId.Length + 1];
            Utf8.Terminate(strId, new Span<byte>(buffer, strId.Length + 1));
            return Native.GetIdWithSeedStr((nint)buffer, seed);
        }

        public static uint GetIdWithSeed(string strId, uint seed)
        {
            var bytes = Encoding.UTF8.GetBytes(strId);
            return GetIdWithSeed(bytes, seed);
        }

        public static uint GetIdWithSeed(int id, uint seed) => Native.GetIdWithSeedInt(id, seed);

        public static bool ItemAdd(Vec2 min, Vec2 max, uint id) =>
            Native.ItemAdd(min.X, min.Y, max.X, max.Y, id) != 0;
    }

    internal static unsafe string FromUtf8(nint pointer)
    {
        var start = (byte*)pointer;
        var length = 0;
        while (start[length] != 0)
            length++;
        return Encoding.UTF8.GetString(start, length);
    }
}
