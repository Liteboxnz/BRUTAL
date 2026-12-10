using System.Runtime.InteropServices;

namespace Brutal.ImGuiApi;

/// <summary>
/// Direct calls into <c>imbindings_api.h</c>. Arguments are primitives and pointers only.
/// </summary>
internal static partial class Native
{
    private const string Lib = "imgui";

    [LibraryImport(Lib, EntryPoint = "igCreateContext")]
    internal static partial nint CreateContext(nint sharedFontAtlas);

    [LibraryImport(Lib, EntryPoint = "igDestroyContext")]
    internal static partial void DestroyContext(nint ctx);

    [LibraryImport(Lib, EntryPoint = "igGetCurrentContext")]
    internal static partial nint GetCurrentContext();

    [LibraryImport(Lib, EntryPoint = "igSetCurrentContext")]
    internal static partial void SetCurrentContext(nint ctx);

    [LibraryImport(Lib, EntryPoint = "igGetIO")]
    internal static partial nint GetIO();

    [LibraryImport(Lib, EntryPoint = "igGetVersion")]
    internal static partial nint GetVersion();

    [LibraryImport(Lib, EntryPoint = "igNewFrame")]
    internal static partial void NewFrame();

    [LibraryImport(Lib, EntryPoint = "igEndFrame")]
    internal static partial void EndFrame();

    [LibraryImport(Lib, EntryPoint = "igRender")]
    internal static partial void Render();

    [LibraryImport(Lib, EntryPoint = "igGetDrawData")]
    internal static partial nint GetDrawData();

    [LibraryImport(Lib, EntryPoint = "igIo_SetConfigFlags")]
    internal static partial void IoSetConfigFlags(nint io, int flags);

    [LibraryImport(Lib, EntryPoint = "igIo_GetConfigFlags")]
    internal static partial int IoGetConfigFlags(nint io);

    [LibraryImport(Lib, EntryPoint = "igIo_SetBackendFlags")]
    internal static partial void IoSetBackendFlags(nint io, int flags);

    [LibraryImport(Lib, EntryPoint = "igIo_GetBackendFlags")]
    internal static partial int IoGetBackendFlags(nint io);

    [LibraryImport(Lib, EntryPoint = "igIo_SetDisplaySize")]
    internal static partial void IoSetDisplaySize(nint io, float x, float y);

    [LibraryImport(Lib, EntryPoint = "igIo_GetDisplaySize")]
    internal static partial void IoGetDisplaySize(nint io, out float x, out float y);

    [LibraryImport(Lib, EntryPoint = "igIo_SetDisplayFramebufferScale")]
    internal static partial void IoSetDisplayFramebufferScale(nint io, float x, float y);

    [LibraryImport(Lib, EntryPoint = "igIo_GetDisplayFramebufferScale")]
    internal static partial void IoGetDisplayFramebufferScale(nint io, out float x, out float y);

    [LibraryImport(Lib, EntryPoint = "igIo_SetDeltaTime")]
    internal static partial void IoSetDeltaTime(nint io, float deltaTime);

    [LibraryImport(Lib, EntryPoint = "igIo_GetDeltaTime")]
    internal static partial float IoGetDeltaTime(nint io);

    [LibraryImport(Lib, EntryPoint = "igIo_SetIniFilename")]
    internal static partial void IoSetIniFilename(nint io, nint filename);

    [LibraryImport(Lib, EntryPoint = "igIo_GetIniFilename")]
    internal static partial nint IoGetIniFilename(nint io);

    [LibraryImport(Lib, EntryPoint = "igIo_GetMousePos")]
    internal static partial void IoGetMousePos(nint io, out float x, out float y);

    [LibraryImport(Lib, EntryPoint = "igIo_GetWantCaptureMouse")]
    internal static partial byte IoGetWantCaptureMouse(nint io);

    [LibraryImport(Lib, EntryPoint = "igIo_GetWantCaptureKeyboard")]
    internal static partial byte IoGetWantCaptureKeyboard(nint io);

    [LibraryImport(Lib, EntryPoint = "igIo_AddMousePosEvent")]
    internal static partial void IoAddMousePosEvent(nint io, float x, float y);

    [LibraryImport(Lib, EntryPoint = "igIo_AddMouseButtonEvent")]
    internal static partial void IoAddMouseButtonEvent(nint io, int button, int down);

    [LibraryImport(Lib, EntryPoint = "igIo_AddMouseWheelEvent")]
    internal static partial void IoAddMouseWheelEvent(nint io, float wheelX, float wheelY);

    [LibraryImport(Lib, EntryPoint = "igIo_AddKeyEvent")]
    internal static partial void IoAddKeyEvent(nint io, int key, int down);

    [LibraryImport(Lib, EntryPoint = "igIo_AddInputCharacter")]
    internal static partial void IoAddInputCharacter(nint io, uint c);

    [LibraryImport(Lib, EntryPoint = "igIo_AddFocusEvent")]
    internal static partial void IoAddFocusEvent(nint io, int focused);

    [LibraryImport(Lib, EntryPoint = "igIo_GetFonts")]
    internal static partial nint IoGetFonts(nint io);

    [LibraryImport(Lib, EntryPoint = "igSetNextWindowSize")]
    internal static partial void SetNextWindowSize(float width, float height, int cond);

    [LibraryImport(Lib, EntryPoint = "igBegin")]
    internal static partial byte Begin(nint name, nint pOpen, int flags);

    [LibraryImport(Lib, EntryPoint = "igEnd")]
    internal static partial void End();

    [LibraryImport(Lib, EntryPoint = "igTextUnformatted")]
    internal static partial void TextUnformatted(nint text, nint textEnd);

    [LibraryImport(Lib, EntryPoint = "igButton")]
    internal static partial byte Button(nint label, float width, float height);

    [LibraryImport(Lib, EntryPoint = "igSameLine")]
    internal static partial void SameLine(float offsetFromStartX, float spacing);

    [LibraryImport(Lib, EntryPoint = "igSliderFloat")]
    internal static partial byte SliderFloat(nint label, ref float value, float valueMin, float valueMax);

    [LibraryImport(Lib, EntryPoint = "igInputText")]
    internal static partial byte InputText(nint label, nint buffer, int bufferSize, int flags);

    [LibraryImport(Lib, EntryPoint = "igTreeNode")]
    internal static partial byte TreeNode(nint label);

    [LibraryImport(Lib, EntryPoint = "igTreeNodeEx")]
    internal static partial byte TreeNodeEx(nint label, int flags);

    [LibraryImport(Lib, EntryPoint = "igTreePop")]
    internal static partial void TreePop();

    [LibraryImport(Lib, EntryPoint = "igCollapsingHeader")]
    internal static partial byte CollapsingHeader(nint label, int flags);

    [LibraryImport(Lib, EntryPoint = "igBeginTable")]
    internal static partial byte BeginTable(nint strId, int columns, int flags, float outerWidth, float outerHeight, float innerWidth);

    [LibraryImport(Lib, EntryPoint = "igEndTable")]
    internal static partial void EndTable();

    [LibraryImport(Lib, EntryPoint = "igTableSetupColumn")]
    internal static partial void TableSetupColumn(nint label, int flags, float initWidthOrWeight);

    [LibraryImport(Lib, EntryPoint = "igTableHeadersRow")]
    internal static partial void TableHeadersRow();

    [LibraryImport(Lib, EntryPoint = "igTableNextRow")]
    internal static partial void TableNextRow(int rowFlags, float minRowHeight);

    [LibraryImport(Lib, EntryPoint = "igTableNextColumn")]
    internal static partial byte TableNextColumn();

    [LibraryImport(Lib, EntryPoint = "igImage")]
    internal static partial void Image(ulong texId, float width, float height, float uv0X, float uv0Y, float uv1X, float uv1Y);

    [LibraryImport(Lib, EntryPoint = "igShowDemoWindow")]
    internal static partial void ShowDemoWindow(nint pOpen);

    [LibraryImport(Lib, EntryPoint = "igDrawData_GetValid")]
    internal static partial byte DrawDataGetValid(nint drawData);

    [LibraryImport(Lib, EntryPoint = "igDrawData_GetTotalVtxCount")]
    internal static partial int DrawDataGetTotalVtxCount(nint drawData);

    [LibraryImport(Lib, EntryPoint = "igDrawData_GetTotalIdxCount")]
    internal static partial int DrawDataGetTotalIdxCount(nint drawData);

    [LibraryImport(Lib, EntryPoint = "igDrawData_GetCmdListCount")]
    internal static partial int DrawDataGetCmdListCount(nint drawData);

    [LibraryImport(Lib, EntryPoint = "igDrawData_GetCmdList")]
    internal static partial nint DrawDataGetCmdList(nint drawData, int index);

    [LibraryImport(Lib, EntryPoint = "igDrawData_GetDisplayPos")]
    internal static partial void DrawDataGetDisplayPos(nint drawData, out float x, out float y);

    [LibraryImport(Lib, EntryPoint = "igDrawData_GetDisplaySize")]
    internal static partial void DrawDataGetDisplaySize(nint drawData, out float x, out float y);

    [LibraryImport(Lib, EntryPoint = "igDrawData_GetFramebufferScale")]
    internal static partial void DrawDataGetFramebufferScale(nint drawData, out float x, out float y);

    [LibraryImport(Lib, EntryPoint = "igDrawData_GetTextureCount")]
    internal static partial int DrawDataGetTextureCount(nint drawData);

    [LibraryImport(Lib, EntryPoint = "igDrawData_GetTexture")]
    internal static partial nint DrawDataGetTexture(nint drawData, int index);

    [LibraryImport(Lib, EntryPoint = "igPlatformIO_GetTextureCount")]
    internal static partial int PlatformIoGetTextureCount();

    [LibraryImport(Lib, EntryPoint = "igPlatformIO_GetTexture")]
    internal static partial nint PlatformIoGetTexture(int index);

    [LibraryImport(Lib, EntryPoint = "igDrawList_GetCmdCount")]
    internal static partial int DrawListGetCmdCount(nint drawList);

    [LibraryImport(Lib, EntryPoint = "igDrawList_GetVtxCount")]
    internal static partial int DrawListGetVtxCount(nint drawList);

    [LibraryImport(Lib, EntryPoint = "igDrawList_GetIdxCount")]
    internal static partial int DrawListGetIdxCount(nint drawList);

    [LibraryImport(Lib, EntryPoint = "igDrawList_GetVtxBuffer")]
    internal static partial void DrawListGetVtxBuffer(nint drawList, out nint data, out int count, out int stride);

    [LibraryImport(Lib, EntryPoint = "igDrawList_GetIdxBuffer")]
    internal static partial void DrawListGetIdxBuffer(nint drawList, out nint data, out int count, out int stride);

    [LibraryImport(Lib, EntryPoint = "igDrawCmd_GetClipRect")]
    internal static partial void DrawCmdGetClipRect(nint drawList, int cmdIndex, out float x1, out float y1, out float x2, out float y2);

    [LibraryImport(Lib, EntryPoint = "igDrawCmd_GetTexID")]
    internal static partial ulong DrawCmdGetTexId(nint drawList, int cmdIndex);

    [LibraryImport(Lib, EntryPoint = "igDrawCmd_GetVtxOffset")]
    internal static partial uint DrawCmdGetVtxOffset(nint drawList, int cmdIndex);

    [LibraryImport(Lib, EntryPoint = "igDrawCmd_GetIdxOffset")]
    internal static partial uint DrawCmdGetIdxOffset(nint drawList, int cmdIndex);

    [LibraryImport(Lib, EntryPoint = "igDrawCmd_GetElemCount")]
    internal static partial uint DrawCmdGetElemCount(nint drawList, int cmdIndex);

    [LibraryImport(Lib, EntryPoint = "igDrawCmd_HasUserCallback")]
    internal static partial byte DrawCmdHasUserCallback(nint drawList, int cmdIndex);

    [LibraryImport(Lib, EntryPoint = "igDrawCmd_IsResetRenderState")]
    internal static partial byte DrawCmdIsResetRenderState(nint drawList, int cmdIndex);

    [LibraryImport(Lib, EntryPoint = "igDrawCmd_InvokeUserCallback")]
    internal static partial void DrawCmdInvokeUserCallback(nint drawList, int cmdIndex);

    [LibraryImport(Lib, EntryPoint = "igTexture_GetStatus")]
    internal static partial int TextureGetStatus(nint tex);

    [LibraryImport(Lib, EntryPoint = "igTexture_SetStatus")]
    internal static partial void TextureSetStatus(nint tex, int status);

    [LibraryImport(Lib, EntryPoint = "igTexture_GetTexID")]
    internal static partial ulong TextureGetTexId(nint tex);

    [LibraryImport(Lib, EntryPoint = "igTexture_SetTexID")]
    internal static partial void TextureSetTexId(nint tex, ulong texId);

    [LibraryImport(Lib, EntryPoint = "igTexture_GetFormat")]
    internal static partial int TextureGetFormat(nint tex);

    [LibraryImport(Lib, EntryPoint = "igTexture_GetWidth")]
    internal static partial int TextureGetWidth(nint tex);

    [LibraryImport(Lib, EntryPoint = "igTexture_GetHeight")]
    internal static partial int TextureGetHeight(nint tex);

    [LibraryImport(Lib, EntryPoint = "igTexture_GetBytesPerPixel")]
    internal static partial int TextureGetBytesPerPixel(nint tex);

    [LibraryImport(Lib, EntryPoint = "igTexture_GetPixels")]
    internal static partial nint TextureGetPixels(nint tex);

    [LibraryImport(Lib, EntryPoint = "igTexture_GetUnusedFrames")]
    internal static partial int TextureGetUnusedFrames(nint tex);

    [LibraryImport(Lib, EntryPoint = "igTexture_GetUpdateRect")]
    internal static partial void TextureGetUpdateRect(nint tex, out int x, out int y, out int w, out int h);

    [LibraryImport(Lib, EntryPoint = "igFontAtlas_GetTexData")]
    internal static partial nint FontAtlasGetTexData(nint atlas);

    [LibraryImport(Lib, EntryPoint = "igFontAtlas_GetTexID")]
    internal static partial ulong FontAtlasGetTexId(nint atlas);

    [LibraryImport(Lib, EntryPoint = "igDrawVert_Stride")]
    internal static partial int DrawVertStride();

    [LibraryImport(Lib, EntryPoint = "igDrawIdx_Stride")]
    internal static partial int DrawIdxStride();
}
