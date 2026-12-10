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

#ifdef __cplusplus
}
#endif
