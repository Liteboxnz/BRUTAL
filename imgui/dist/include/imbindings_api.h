//-----------------------------------------------------------------------------
// C ABI in front of Dear ImGui.
//
// ImGuiIO, ImDrawData, ImDrawList, and ImTextureData contain pointers, so
// their field offsets differ between 64-bit desktop and wasm32. C# must not
// mirror those structs. These functions take and return only pointers, ints,
// floats, and bytes, which have one calling convention on every RID we ship.
//
// Aggregates such as ImVec2 are passed as separate floats. Returning them
// by value is a different ABI on MSVC and on the SysV/wasm compilers.
// ImTextureID is an ImU64 and is passed as uint64_t, which is 8 bytes on
// wasm32 and on 64-bit desktop.
//-----------------------------------------------------------------------------

#pragma once

#include <stdint.h>

#ifdef __cplusplus
extern "C" {
#endif

void* igCreateContext(void* shared_font_atlas);
void igDestroyContext(void* ctx);
void* igGetCurrentContext(void);
void igSetCurrentContext(void* ctx);

void* igGetIO(void);
const char* igGetVersion(void);

void igNewFrame(void);
void igEndFrame(void);
void igRender(void);
void* igGetDrawData(void);

void igIo_SetConfigFlags(void* io, int flags);
int igIo_GetConfigFlags(void* io);
void igIo_SetBackendFlags(void* io, int flags);
int igIo_GetBackendFlags(void* io);
void igIo_SetDisplaySize(void* io, float x, float y);
void igIo_GetDisplaySize(void* io, float* x, float* y);
void igIo_SetDisplayFramebufferScale(void* io, float x, float y);
void igIo_GetDisplayFramebufferScale(void* io, float* x, float* y);
void igIo_SetDeltaTime(void* io, float delta_time);
float igIo_GetDeltaTime(void* io);

// Copies filename into storage owned by this library, then stores that pointer
// in ImGuiIO. A null filename disables the ini file. The caller's bytes do not
// need to outlive the call. The copy is freed on the next set and on
// igDestroyContext.
void igIo_SetIniFilename(void* io, const char* filename);
const char* igIo_GetIniFilename(void* io);

void igIo_GetMousePos(void* io, float* x, float* y);
uint8_t igIo_GetWantCaptureMouse(void* io);
uint8_t igIo_GetWantCaptureKeyboard(void* io);
void igIo_AddMousePosEvent(void* io, float x, float y);
void igIo_AddMouseButtonEvent(void* io, int button, int down);
void igIo_AddMouseWheelEvent(void* io, float wheel_x, float wheel_y);
void igIo_AddKeyEvent(void* io, int key, int down);
void igIo_AddInputCharacter(void* io, unsigned int c);
void igIo_AddFocusEvent(void* io, int focused);
void* igIo_GetFonts(void* io);

void igSetNextWindowSize(float width, float height, int cond);
uint8_t igBegin(const char* name, uint8_t* p_open, int flags);
void igEnd(void);
void igTextUnformatted(const char* text, const char* text_end);
uint8_t igButton(const char* label, float width, float height);
void igSameLine(float offset_from_start_x, float spacing);
uint8_t igSliderFloat(const char* label, float* value, float value_min, float value_max);
uint8_t igInputText(const char* label, char* buf, int buf_size, int flags);
uint8_t igTreeNode(const char* label);
uint8_t igTreeNodeEx(const char* label, int flags);
void igTreePop(void);
uint8_t igCollapsingHeader(const char* label, int flags);
uint8_t igBeginTable(const char* str_id, int columns, int flags, float outer_width, float outer_height, float inner_width);
void igEndTable(void);
void igTableSetupColumn(const char* label, int flags, float init_width_or_weight);
void igTableHeadersRow(void);
void igTableNextRow(int row_flags, float min_row_height);
uint8_t igTableNextColumn(void);
void igImage(uint64_t tex_id, float width, float height, float uv0_x, float uv0_y, float uv1_x, float uv1_y);
void igShowDemoWindow(uint8_t* p_open);

uint8_t igDrawData_GetValid(void* draw_data);
int igDrawData_GetTotalVtxCount(void* draw_data);
int igDrawData_GetTotalIdxCount(void* draw_data);
int igDrawData_GetCmdListCount(void* draw_data);
void* igDrawData_GetCmdList(void* draw_data, int index);
void igDrawData_GetDisplayPos(void* draw_data, float* x, float* y);
void igDrawData_GetDisplaySize(void* draw_data, float* x, float* y);
void igDrawData_GetFramebufferScale(void* draw_data, float* x, float* y);
int igDrawData_GetTextureCount(void* draw_data);
void* igDrawData_GetTexture(void* draw_data, int index);

int igPlatformIO_GetTextureCount(void);
void* igPlatformIO_GetTexture(int index);

int igDrawList_GetCmdCount(void* draw_list);
int igDrawList_GetVtxCount(void* draw_list);
int igDrawList_GetIdxCount(void* draw_list);
// data is the first vertex or index. stride is sizeof(ImDrawVert) or sizeof(ImDrawIdx).
// The pointer is valid until the next NewFrame.
void igDrawList_GetVtxBuffer(void* draw_list, void** data, int* count, int* stride);
void igDrawList_GetIdxBuffer(void* draw_list, void** data, int* count, int* stride);
void igDrawCmd_GetClipRect(void* draw_list, int cmd_index, float* x1, float* y1, float* x2, float* y2);
uint64_t igDrawCmd_GetTexID(void* draw_list, int cmd_index);
unsigned int igDrawCmd_GetVtxOffset(void* draw_list, int cmd_index);
unsigned int igDrawCmd_GetIdxOffset(void* draw_list, int cmd_index);
unsigned int igDrawCmd_GetElemCount(void* draw_list, int cmd_index);
uint8_t igDrawCmd_HasUserCallback(void* draw_list, int cmd_index);
uint8_t igDrawCmd_IsResetRenderState(void* draw_list, int cmd_index);
void igDrawCmd_InvokeUserCallback(void* draw_list, int cmd_index);

int igTexture_GetStatus(void* tex);
void igTexture_SetStatus(void* tex, int status);
uint64_t igTexture_GetTexID(void* tex);
void igTexture_SetTexID(void* tex, uint64_t tex_id);
int igTexture_GetFormat(void* tex);
int igTexture_GetWidth(void* tex);
int igTexture_GetHeight(void* tex);
int igTexture_GetBytesPerPixel(void* tex);
void* igTexture_GetPixels(void* tex);
int igTexture_GetUnusedFrames(void* tex);
void igTexture_GetUpdateRect(void* tex, int* x, int* y, int* w, int* h);

void* igFontAtlas_GetTexData(void* atlas);
uint64_t igFontAtlas_GetTexID(void* atlas);

int igDrawVert_Stride(void);
int igDrawIdx_Stride(void);

// Fonts. Glyph ranges are a zero-terminated list of inclusive pairs, as uint32
// code points. The library copies them. A null range list uses ImGui's default.
void igFontAtlas_SetFontLoader(void* atlas, const void* font_loader);
void* igFontAtlas_AddFontDefault(void* atlas);
void* igFontAtlas_AddFontFromFileTTF(void* atlas, const char* filename, float size_pixels, const uint32_t* glyph_ranges);

// Docking builder. Node ids are ImGuiID. Split writes the two child ids.
unsigned int igGetID(const char* str_id);
void igDockSpace(unsigned int dockspace_id, float width, float height, int flags);
void igDockBuilder_RemoveNode(unsigned int node_id);
unsigned int igDockBuilder_AddNode(unsigned int node_id, int flags);
void igDockBuilder_SetNodeSize(unsigned int node_id, float width, float height);
unsigned int igDockBuilder_SplitNode(unsigned int node_id, int split_dir, float size_ratio, unsigned int* out_id_at_dir, unsigned int* out_id_opposite);
void igDockBuilder_DockWindow(const char* window_name, unsigned int node_id);
void igDockBuilder_Finish(unsigned int node_id);

void* igGetWindowDrawList(void);
void igGetContentRegionAvail(float* x, float* y);
void igGetCursorScreenPos(float* x, float* y);
void* igGetMainViewport(void);
void igViewport_GetPos(void* viewport, float* x, float* y);
void igViewport_GetSize(void* viewport, float* x, float* y);
void igViewport_GetWorkPos(void* viewport, float* x, float* y);
void igViewport_GetWorkSize(void* viewport, float* x, float* y);
unsigned int igViewport_GetID(void* viewport);
int igViewport_GetFlags(void* viewport);
void* igViewport_GetDrawData(void* viewport);

void igIo_SetBackendRendererName(void* io, const char* name);
void igIo_SetBackendPlatformName(void* io, const char* name);
void igIo_SetBackendRendererUserData(void* io, void* data);
void* igIo_GetBackendRendererUserData(void* io);
void igIo_SetBackendPlatformUserData(void* io, void* data);
void* igIo_GetBackendPlatformUserData(void* io);
void igIo_AddMouseViewportEvent(void* io, unsigned int id);
float igIo_GetMouseWheel(void* io);
void igIo_GetMouseDelta(void* io, float* x, float* y);

int igGetMouseCursor(void);
int igGetFrameCount(void);
void igDestroyPlatformWindows(void);
// fn is void (*)(void* viewport). ImGui calls it with the viewport pointer.
void igPlatformIO_SetRendererRenderWindow(void* fn);

int igTexture_GetUpdateCount(void* tex);
void igTexture_GetUpdate(void* tex, int index, int* x, int* y, int* w, int* h);
void* igTexture_GetPixelsAt(void* tex, int x, int y);
int igTexture_GetRefCount(void* tex);

void igDrawList_AddLine(void* draw_list, float x1, float y1, float x2, float y2, unsigned int color, float thickness);
void igDrawList_AddRect(void* draw_list, float x1, float y1, float x2, float y2, unsigned int color, float rounding, int flags, float thickness);
void igDrawList_AddRectFilled(void* draw_list, float x1, float y1, float x2, float y2, unsigned int color, float rounding, int flags);
void igDrawList_AddText(void* draw_list, float x, float y, unsigned int color, const char* text, const char* text_end);
void igDrawList_AddCircle(void* draw_list, float x, float y, float radius, unsigned int color, int segments, float thickness);
void igDrawList_AddCircleFilled(void* draw_list, float x, float y, float radius, unsigned int color, int segments);
void igDrawList_AddTriangleFilled(void* draw_list, float ax, float ay, float bx, float by, float cx, float cy, unsigned int color);
void igDrawList_AddPolyline(void* draw_list, const float* points, int point_count, unsigned int color, int flags, float thickness);
void igDrawList_AddConvexPolyFilled(void* draw_list, const float* points, int point_count, unsigned int color);
void igDrawList_AddImage(void* draw_list, uint64_t tex_id, float x1, float y1, float x2, float y2, float uv0_x, float uv0_y, float uv1_x, float uv1_y, unsigned int color);
void igDrawList_PushClipRect(void* draw_list, float x1, float y1, float x2, float y2, int intersect);
void igDrawList_PopClipRect(void* draw_list);
void igDrawList_PathArcTo(void* draw_list, float x, float y, float radius, float a_min, float a_max, int segments);
void igDrawList_PathStroke(void* draw_list, unsigned int color, int flags, float thickness);
void igDrawList_ChannelsSplit(void* draw_list, int count);
void igDrawList_ChannelsSetCurrent(void* draw_list, int channel);
void igDrawList_ChannelsMerge(void* draw_list);
int igDrawList_GetChannelCount(void* draw_list);
void igDrawList_GrowChannels(void* draw_list, int num_channels);
void igDrawList_SwapChannels(void* draw_list, int lhs, int rhs);
void* igDrawList_GetOwnerWindow(void* draw_list);
void igDrawList_AddQuad(void* draw_list, float ax, float ay, float bx, float by, float cx, float cy, float dx, float dy, unsigned int color, float thickness);
void igDrawList_AddQuadFilled(void* draw_list, float ax, float ay, float bx, float by, float cx, float cy, float dx, float dy, unsigned int color);
void igDrawList_AddTriangle(void* draw_list, float ax, float ay, float bx, float by, float cx, float cy, unsigned int color, float thickness);
void igDrawList_AddBezierCubic(void* draw_list, float x1, float y1, float x2, float y2, float x3, float y3, float x4, float y4, unsigned int color, float thickness, int num_segments);

void igSetNextWindowPos(float x, float y, int cond);
void igPushStyleColor(int idx, unsigned int col);
void igPopStyleColor(int count);
void igPushStyleVarFloat(int idx, float value);
void igPushStyleVarVec2(int idx, float x, float y);
void igPopStyleVar(int count);
int igBeginChild(const char* str_id, float width, float height, int child_flags, int window_flags);
void igEndChild(void);
void igBeginGroup(void);
void igEndGroup(void);
void igPushIDStr(const char* str_id);
void igPushIDInt(int id);
void igPopID(void);
void igSetCursorPos(float x, float y);
void igSetCursorScreenPos(float x, float y);
void igGetWindowSize(float* x, float* y);
void igGetMousePos(float* x, float* y);
void igGetItemRectMin(float* x, float* y);
void igGetItemRectMax(float* x, float* y);
int igIsWindowHovered(int flags);
int igIsWindowFocused(int flags);
int igIsMouseClicked(int button, int repeat);
int igIsMouseReleased(int button);
int igIsMouseDown(int button);
int igIsMouseDragging(int button, float lock_threshold);
int igIsMouseHoveringRect(float x1, float y1, float x2, float y2, int clip);
int igIsAnyItemHovered(void);
int igIsAnyItemActive(void);
int igIsItemActive(void);
int igIsKeyPressed(int key, int repeat);
void igSetNextFrameWantCaptureMouse(int want);
void igSetNextItemWidth(float width);
unsigned int igColorConvertFloat4ToU32(float r, float g, float b, float a);
unsigned int igGetIDWithSeedStr(const char* str_id, unsigned int seed);
unsigned int igGetIDWithSeedInt(int n, unsigned int seed);
int igItemAdd(float x1, float y1, float x2, float y2, unsigned int id);
unsigned int igGetActiveId(void);
void* igGetHoveredWindow(void);
void igWindow_GetInnerRect(void* window, float* x1, float* y1, float* x2, float* y2);
int igIo_GetMouseDown(void* io, int button);
int igIo_GetKeyCtrl(void* io);
float igIo_GetMouseDragMaxDistanceSqr(void* io, int button);

// Desktop exports. browser-wasm does not link these; the FreeType and ImPlot
// assemblies are the only callers, and the web target does not reference them.
void* igFreeType_GetFontLoader(void);
void* ipCreateContext(void);
void ipDestroyContext(void* ctx);
void ipSetImGuiContext(void* ctx);
uint8_t ipBeginPlot(const char* title, float width, float height, int flags);
void ipEndPlot(void);
void ipSetupAxis(int axis, const char* label, int flags);
void ipSetupAxisLimits(int axis, double v_min, double v_max, int cond);
void ipPlotLine(const char* label, const float* values, int count, double xscale, double xstart, int flags, int offset);

// Widgets and style used by the desktop editor. These call Dear ImGui directly, so every RID that
// links imgui exports them. browser-wasm can ignore the symbols when the managed caller is trimmed.
void igStyleColorsDark(void);
void igStyle_SetFloat(int field, float value);
float igStyle_GetFloat(int field);
void igStyle_SetVec2(int field, float x, float y);
void igStyle_GetVec2(int field, float* x, float* y);
void igStyle_SetColor(int index, float r, float g, float b, float a);
void igStyle_GetColor(int index, float* r, float* g, float* b, float* a);
void igTextDisabled(const char* text);
void igTextWrapped(const char* text);
void igLabelText(const char* label, const char* text);
void igSeparator(void);
void igSpacing(void);
void igDummy(float x, float y);
float igGetFrameHeight(void);
float igGetFrameHeightWithSpacing(void);
float igGetCursorPosX(void);
void igSetCursorPosX(float x);
float igGetWindowWidth(void);
void igCalcTextSize(const char* text, float* x, float* y);
void igSetWindowFocus(const char* name);
void igSetItemTooltip(const char* text);
void igSetNextWindowViewport(unsigned int id);
int igIsItemHovered(int flags);
int igIsItemClicked(int button);
int igIsItemDeactivatedAfterEdit(void);
int igIsItemToggledOpen(void);
int igIsKeyDown(int key);
int igIsMouseDoubleClicked(int button);
void igSetMouseCursor(int cursor);
int igBeginMenuBar(void);
void igEndMenuBar(void);
int igBeginMenu(const char* label, int enabled);
void igEndMenu(void);
int igMenuItem(const char* label, const char* shortcut, int selected, int enabled);
void igBeginDisabled(int disabled);
void igEndDisabled(void);
void igOpenPopup(const char* id, int flags);
int igBeginPopup(const char* id, int flags);
int igBeginPopupContextItem(const char* id, int flags);
void igEndPopup(void);
int igCheckbox(const char* label, uint8_t* value);
int igSelectable(const char* label, int selected, int flags, float width, float height);
int igDragFloat(const char* label, float* value, float speed, float v_min, float v_max, const char* format);
int igDragFloatN(const char* label, float* value, int components, float speed, float v_min, float v_max, const char* format);
int igDragInt(const char* label, int* value, float speed, int v_min, int v_max);
int igColorEdit3(const char* label, float* color);
int igColorEdit4(const char* label, float* color);
int igCombo(const char* label, int* current, const char* items);
int igBeginCombo(const char* label, const char* preview, int flags);
void igEndCombo(void);
int igInputTextMultiline(const char* label, char* buffer, int buffer_size, float width, float height);
int igInvisibleButton(const char* id, float width, float height);
void igPushFont(void* font, float size);
void igPopFont(void);
void* igGetFont(void);
float igGetFontSize(void);
void igPushItemWidth(float width);
void igPopItemWidth(void);
void igPushTextWrapPos(float x);
void igPopTextWrapPos(void);
void igSetItemDefaultFocus(void);
void igSetNextItemOpen(int is_open, int cond);
unsigned int igGetColorU32Col(int idx, float alpha_mul);
unsigned int igGetColorU32Vec4(float r, float g, float b, float a);
void igImageTexture(uint64_t tex_id, float width, float height, float uv0_x, float uv0_y, float uv1_x, float uv1_y);
void igImageWithBg(uint64_t tex_id, float width, float height, float uv0_x, float uv0_y, float uv1_x, float uv1_y, float bg_r, float bg_g, float bg_b, float bg_a, float tint_r, float tint_g, float tint_b, float tint_a);
void igTableSetupScrollFreeze(int cols, int rows);
int igBeginDragDropSource(int flags);
int igSetDragDropPayload(const char* type, const void* data, int size);
void igEndDragDropSource(void);
int igBeginDragDropTarget(void);
void* igAcceptDragDropPayload(const char* type, int flags);
void* igGetDragDropPayload(void);
void igEndDragDropTarget(void);
int igPayload_IsDataType(void* payload, const char* type);
int igPayload_IsDelivery(void* payload);
int igPayload_GetDataSize(void* payload);
void* igPayload_GetData(void* payload);
const char* igFont_GetDebugName(void* font);
int igIo_GetKeyAlt(void* io);
int igIo_GetKeyShift(void* io);
int igIo_GetWantTextInput(void* io);
void igDrawList_AddRectFilledMultiColor(void* draw_list, float x1, float y1, float x2, float y2, unsigned int ul, unsigned int ur, unsigned int br, unsigned int bl);
void igDrawList_AddImageQuad(void* draw_list, uint64_t tex_id, const float* pos, const float* uv, unsigned int color);
void igDrawList_AddTextFont(void* draw_list, void* font, float font_size, float x, float y, unsigned int color, const char* text, float wrap_width, const float* clip);

#ifdef __cplusplus
}
#endif
