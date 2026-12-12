using System.Runtime.InteropServices;

namespace Brutal.ImGuiApi;

internal static partial class Native
{
    [LibraryImport(Lib, EntryPoint = "igFontAtlas_SetFontLoader")]
    internal static partial void FontAtlasSetFontLoader(nint atlas, nint fontLoader);

    [LibraryImport(Lib, EntryPoint = "igFontAtlas_AddFontDefault")]
    internal static partial nint FontAtlasAddFontDefault(nint atlas);

    [LibraryImport(Lib, EntryPoint = "igFontAtlas_AddFontFromFileTTF")]
    internal static partial nint FontAtlasAddFontFromFileTtf(nint atlas, nint filename, float sizePixels, nint glyphRanges);

    [LibraryImport(Lib, EntryPoint = "igGetID")]
    internal static partial uint GetId(nint strId);

    [LibraryImport(Lib, EntryPoint = "igDockSpace")]
    internal static partial void DockSpace(uint dockspaceId, float width, float height, int flags);

    [LibraryImport(Lib, EntryPoint = "igDockBuilder_RemoveNode")]
    internal static partial void DockBuilderRemoveNode(uint nodeId);

    [LibraryImport(Lib, EntryPoint = "igDockBuilder_AddNode")]
    internal static partial uint DockBuilderAddNode(uint nodeId, int flags);

    [LibraryImport(Lib, EntryPoint = "igDockBuilder_SetNodeSize")]
    internal static partial void DockBuilderSetNodeSize(uint nodeId, float width, float height);

    [LibraryImport(Lib, EntryPoint = "igDockBuilder_SplitNode")]
    internal static partial uint DockBuilderSplitNode(uint nodeId, int splitDir, float sizeRatio, out uint outIdAtDir, out uint outIdOpposite);

    [LibraryImport(Lib, EntryPoint = "igDockBuilder_DockWindow")]
    internal static partial void DockBuilderDockWindow(nint windowName, uint nodeId);

    [LibraryImport(Lib, EntryPoint = "igDockBuilder_Finish")]
    internal static partial void DockBuilderFinish(uint nodeId);

    [LibraryImport(Lib, EntryPoint = "igGetWindowDrawList")]
    internal static partial nint GetWindowDrawList();

    [LibraryImport(Lib, EntryPoint = "igGetContentRegionAvail")]
    internal static partial void GetContentRegionAvail(out float x, out float y);

    [LibraryImport(Lib, EntryPoint = "igGetCursorScreenPos")]
    internal static partial void GetCursorScreenPos(out float x, out float y);

    [LibraryImport(Lib, EntryPoint = "igGetMainViewport")]
    internal static partial nint GetMainViewport();

    [LibraryImport(Lib, EntryPoint = "igViewport_GetPos")]
    internal static partial void ViewportGetPos(nint viewport, out float x, out float y);

    [LibraryImport(Lib, EntryPoint = "igViewport_GetSize")]
    internal static partial void ViewportGetSize(nint viewport, out float x, out float y);

    [LibraryImport(Lib, EntryPoint = "igViewport_GetWorkPos")]
    internal static partial void ViewportGetWorkPos(nint viewport, out float x, out float y);

    [LibraryImport(Lib, EntryPoint = "igViewport_GetWorkSize")]
    internal static partial void ViewportGetWorkSize(nint viewport, out float x, out float y);

    [LibraryImport(Lib, EntryPoint = "igViewport_GetID")]
    internal static partial uint ViewportGetId(nint viewport);

    [LibraryImport(Lib, EntryPoint = "igViewport_GetFlags")]
    internal static partial int ViewportGetFlags(nint viewport);

    [LibraryImport(Lib, EntryPoint = "igViewport_GetDrawData")]
    internal static partial nint ViewportGetDrawData(nint viewport);

    [LibraryImport(Lib, EntryPoint = "igIo_SetBackendRendererName")]
    internal static partial void IoSetBackendRendererName(nint io, nint name);

    [LibraryImport(Lib, EntryPoint = "igIo_SetBackendPlatformName")]
    internal static partial void IoSetBackendPlatformName(nint io, nint name);

    [LibraryImport(Lib, EntryPoint = "igIo_SetBackendRendererUserData")]
    internal static partial void IoSetBackendRendererUserData(nint io, nint data);

    [LibraryImport(Lib, EntryPoint = "igIo_GetBackendRendererUserData")]
    internal static partial nint IoGetBackendRendererUserData(nint io);

    [LibraryImport(Lib, EntryPoint = "igIo_SetBackendPlatformUserData")]
    internal static partial void IoSetBackendPlatformUserData(nint io, nint data);

    [LibraryImport(Lib, EntryPoint = "igIo_GetBackendPlatformUserData")]
    internal static partial nint IoGetBackendPlatformUserData(nint io);

    [LibraryImport(Lib, EntryPoint = "igIo_AddMouseViewportEvent")]
    internal static partial void IoAddMouseViewportEvent(nint io, uint id);

    [LibraryImport(Lib, EntryPoint = "igIo_GetMouseWheel")]
    internal static partial float IoGetMouseWheel(nint io);

    [LibraryImport(Lib, EntryPoint = "igIo_GetMouseDelta")]
    internal static partial void IoGetMouseDelta(nint io, out float x, out float y);

    [LibraryImport(Lib, EntryPoint = "igGetMouseCursor")]
    internal static partial int GetMouseCursor();

    [LibraryImport(Lib, EntryPoint = "igGetFrameCount")]
    internal static partial int GetFrameCount();

    [LibraryImport(Lib, EntryPoint = "igDestroyPlatformWindows")]
    internal static partial void DestroyPlatformWindows();

    [LibraryImport(Lib, EntryPoint = "igPlatformIO_SetRendererRenderWindow")]
    internal static partial void PlatformIoSetRendererRenderWindow(nint fn);

    [LibraryImport(Lib, EntryPoint = "igTexture_GetUpdateCount")]
    internal static partial int TextureGetUpdateCount(nint tex);

    [LibraryImport(Lib, EntryPoint = "igTexture_GetUpdate")]
    internal static partial void TextureGetUpdate(nint tex, int index, out int x, out int y, out int w, out int h);

    [LibraryImport(Lib, EntryPoint = "igTexture_GetPixelsAt")]
    internal static partial nint TextureGetPixelsAt(nint tex, int x, int y);

    [LibraryImport(Lib, EntryPoint = "igTexture_GetRefCount")]
    internal static partial int TextureGetRefCount(nint tex);

    [LibraryImport(Lib, EntryPoint = "igDrawList_AddLine")]
    internal static partial void DrawListAddLine(nint drawList, float x1, float y1, float x2, float y2, uint color, float thickness);

    [LibraryImport(Lib, EntryPoint = "igDrawList_AddRect")]
    internal static partial void DrawListAddRect(nint drawList, float x1, float y1, float x2, float y2, uint color, float rounding, int flags, float thickness);

    [LibraryImport(Lib, EntryPoint = "igDrawList_AddRectFilled")]
    internal static partial void DrawListAddRectFilled(nint drawList, float x1, float y1, float x2, float y2, uint color, float rounding, int flags);

    [LibraryImport(Lib, EntryPoint = "igDrawList_AddText")]
    internal static partial void DrawListAddText(nint drawList, float x, float y, uint color, nint text, nint textEnd);

    [LibraryImport(Lib, EntryPoint = "igDrawList_AddCircle")]
    internal static partial void DrawListAddCircle(nint drawList, float x, float y, float radius, uint color, int segments, float thickness);

    [LibraryImport(Lib, EntryPoint = "igDrawList_AddCircleFilled")]
    internal static partial void DrawListAddCircleFilled(nint drawList, float x, float y, float radius, uint color, int segments);

    [LibraryImport(Lib, EntryPoint = "igDrawList_AddTriangleFilled")]
    internal static partial void DrawListAddTriangleFilled(nint drawList, float ax, float ay, float bx, float by, float cx, float cy, uint color);

    [LibraryImport(Lib, EntryPoint = "igDrawList_AddPolyline")]
    internal static partial void DrawListAddPolyline(nint drawList, nint points, int pointCount, uint color, int flags, float thickness);

    [LibraryImport(Lib, EntryPoint = "igDrawList_AddConvexPolyFilled")]
    internal static partial void DrawListAddConvexPolyFilled(nint drawList, nint points, int pointCount, uint color);

    [LibraryImport(Lib, EntryPoint = "igDrawList_AddImage")]
    internal static partial void DrawListAddImage(nint drawList, ulong texId, float x1, float y1, float x2, float y2, float uv0X, float uv0Y, float uv1X, float uv1Y, uint color);

    [LibraryImport(Lib, EntryPoint = "igDrawList_PushClipRect")]
    internal static partial void DrawListPushClipRect(nint drawList, float x1, float y1, float x2, float y2, int intersect);

    [LibraryImport(Lib, EntryPoint = "igDrawList_PopClipRect")]
    internal static partial void DrawListPopClipRect(nint drawList);

    [LibraryImport(Lib, EntryPoint = "igDrawList_PathArcTo")]
    internal static partial void DrawListPathArcTo(nint drawList, float x, float y, float radius, float aMin, float aMax, int segments);

    [LibraryImport(Lib, EntryPoint = "igDrawList_PathStroke")]
    internal static partial void DrawListPathStroke(nint drawList, uint color, int flags, float thickness);

    [LibraryImport(Lib, EntryPoint = "igDrawList_ChannelsSplit")]
    internal static partial void DrawListChannelsSplit(nint drawList, int count);

    [LibraryImport(Lib, EntryPoint = "igDrawList_ChannelsSetCurrent")]
    internal static partial void DrawListChannelsSetCurrent(nint drawList, int channel);

    [LibraryImport(Lib, EntryPoint = "igDrawList_ChannelsMerge")]
    internal static partial void DrawListChannelsMerge(nint drawList);
}
