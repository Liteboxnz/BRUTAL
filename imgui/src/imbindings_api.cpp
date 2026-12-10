#include "imbindings_api.h"

#include "imgui.h"

#include <string>
#include <unordered_map>

namespace
{

std::unordered_map<ImGuiIO*, std::string> g_owned_ini;

ImGuiIO* io_of(void* io)
{
    return static_cast<ImGuiIO*>(io);
}

ImDrawData* draw_data_of(void* draw_data)
{
    return static_cast<ImDrawData*>(draw_data);
}

ImDrawList* draw_list_of(void* draw_list)
{
    return static_cast<ImDrawList*>(draw_list);
}

ImTextureData* texture_of(void* tex)
{
    return static_cast<ImTextureData*>(tex);
}

const ImDrawCmd* cmd_at(void* draw_list, int index)
{
    ImDrawList* list = draw_list_of(draw_list);
    if (list == nullptr || index < 0 || index >= list->CmdBuffer.Size)
        return nullptr;
    return &list->CmdBuffer[index];
}

void write_vec2(const ImVec2& value, float* x, float* y)
{
    if (x)
        *x = value.x;
    if (y)
        *y = value.y;
}

void release_ini(ImGuiIO* io)
{
    if (io == nullptr)
        return;
    g_owned_ini.erase(io);
}

} // namespace

void* igCreateContext(void* shared_font_atlas)
{
    return ImGui::CreateContext(static_cast<ImFontAtlas*>(shared_font_atlas));
}

void igDestroyContext(void* ctx)
{
    ImGuiContext* previous = ImGui::GetCurrentContext();
    ImGuiContext* context = ctx ? static_cast<ImGuiContext*>(ctx) : previous;
    if (context)
    {
        ImGui::SetCurrentContext(context);
        release_ini(&ImGui::GetIO());
    }
    ImGui::DestroyContext(static_cast<ImGuiContext*>(ctx));
    if (previous && previous != context)
        ImGui::SetCurrentContext(previous);
}

void* igGetCurrentContext(void)
{
    return ImGui::GetCurrentContext();
}

void igSetCurrentContext(void* ctx)
{
    ImGui::SetCurrentContext(static_cast<ImGuiContext*>(ctx));
}

void* igGetIO(void)
{
    return &ImGui::GetIO();
}

const char* igGetVersion(void)
{
    return ImGui::GetVersion();
}

void igNewFrame(void)
{
    ImGui::NewFrame();
}

void igEndFrame(void)
{
    ImGui::EndFrame();
}

void igRender(void)
{
    ImGui::Render();
}

void* igGetDrawData(void)
{
    return ImGui::GetDrawData();
}

void igIo_SetConfigFlags(void* io, int flags)
{
    io_of(io)->ConfigFlags = flags;
}

int igIo_GetConfigFlags(void* io)
{
    return io_of(io)->ConfigFlags;
}

void igIo_SetBackendFlags(void* io, int flags)
{
    io_of(io)->BackendFlags = flags;
}

int igIo_GetBackendFlags(void* io)
{
    return io_of(io)->BackendFlags;
}

void igIo_SetDisplaySize(void* io, float x, float y)
{
    io_of(io)->DisplaySize = ImVec2(x, y);
}

void igIo_GetDisplaySize(void* io, float* x, float* y)
{
    write_vec2(io_of(io)->DisplaySize, x, y);
}

void igIo_SetDisplayFramebufferScale(void* io, float x, float y)
{
    io_of(io)->DisplayFramebufferScale = ImVec2(x, y);
}

void igIo_GetDisplayFramebufferScale(void* io, float* x, float* y)
{
    write_vec2(io_of(io)->DisplayFramebufferScale, x, y);
}

void igIo_SetDeltaTime(void* io, float delta_time)
{
    io_of(io)->DeltaTime = delta_time;
}

float igIo_GetDeltaTime(void* io)
{
    return io_of(io)->DeltaTime;
}

void igIo_SetIniFilename(void* io, const char* filename)
{
    ImGuiIO* pointer = io_of(io);
    if (filename == nullptr)
    {
        release_ini(pointer);
        pointer->IniFilename = nullptr;
        return;
    }

    std::string& stored = g_owned_ini[pointer];
    stored.assign(filename);
    pointer->IniFilename = stored.c_str();
}

const char* igIo_GetIniFilename(void* io)
{
    return io_of(io)->IniFilename;
}

void igIo_GetMousePos(void* io, float* x, float* y)
{
    write_vec2(io_of(io)->MousePos, x, y);
}

uint8_t igIo_GetWantCaptureMouse(void* io)
{
    return io_of(io)->WantCaptureMouse ? 1 : 0;
}

uint8_t igIo_GetWantCaptureKeyboard(void* io)
{
    return io_of(io)->WantCaptureKeyboard ? 1 : 0;
}

void igIo_AddMousePosEvent(void* io, float x, float y)
{
    io_of(io)->AddMousePosEvent(x, y);
}

void igIo_AddMouseButtonEvent(void* io, int button, int down)
{
    io_of(io)->AddMouseButtonEvent(button, down != 0);
}

void igIo_AddMouseWheelEvent(void* io, float wheel_x, float wheel_y)
{
    io_of(io)->AddMouseWheelEvent(wheel_x, wheel_y);
}

void igIo_AddKeyEvent(void* io, int key, int down)
{
    io_of(io)->AddKeyEvent(static_cast<ImGuiKey>(key), down != 0);
}

void igIo_AddInputCharacter(void* io, unsigned int c)
{
    io_of(io)->AddInputCharacter(c);
}

void igIo_AddFocusEvent(void* io, int focused)
{
    io_of(io)->AddFocusEvent(focused != 0);
}

void* igIo_GetFonts(void* io)
{
    return io_of(io)->Fonts;
}

void igSetNextWindowSize(float width, float height, int cond)
{
    ImGui::SetNextWindowSize(ImVec2(width, height), cond);
}

uint8_t igBegin(const char* name, uint8_t* p_open, int flags)
{
    bool open = false;
    bool* open_ptr = nullptr;
    if (p_open)
    {
        open = *p_open != 0;
        open_ptr = &open;
    }
    const bool visible = ImGui::Begin(name, open_ptr, flags);
    if (p_open)
        *p_open = open ? 1 : 0;
    return visible ? 1 : 0;
}

void igEnd(void)
{
    ImGui::End();
}

void igTextUnformatted(const char* text, const char* text_end)
{
    ImGui::TextUnformatted(text, text_end);
}

uint8_t igButton(const char* label, float width, float height)
{
    return ImGui::Button(label, ImVec2(width, height)) ? 1 : 0;
}

void igSameLine(float offset_from_start_x, float spacing)
{
    ImGui::SameLine(offset_from_start_x, spacing);
}

uint8_t igSliderFloat(const char* label, float* value, float value_min, float value_max)
{
    return ImGui::SliderFloat(label, value, value_min, value_max) ? 1 : 0;
}

uint8_t igInputText(const char* label, char* buf, int buf_size, int flags)
{
    if (buf == nullptr || buf_size <= 0)
        return 0;
    return ImGui::InputText(label, buf, static_cast<size_t>(buf_size), flags) ? 1 : 0;
}

uint8_t igTreeNode(const char* label)
{
    return ImGui::TreeNode(label) ? 1 : 0;
}

uint8_t igTreeNodeEx(const char* label, int flags)
{
    return ImGui::TreeNodeEx(label, flags) ? 1 : 0;
}

void igTreePop(void)
{
    ImGui::TreePop();
}

uint8_t igCollapsingHeader(const char* label, int flags)
{
    return ImGui::CollapsingHeader(label, flags) ? 1 : 0;
}

uint8_t igBeginTable(const char* str_id, int columns, int flags, float outer_width, float outer_height, float inner_width)
{
    return ImGui::BeginTable(str_id, columns, flags, ImVec2(outer_width, outer_height), inner_width) ? 1 : 0;
}

void igEndTable(void)
{
    ImGui::EndTable();
}

void igTableSetupColumn(const char* label, int flags, float init_width_or_weight)
{
    ImGui::TableSetupColumn(label, flags, init_width_or_weight);
}

void igTableHeadersRow(void)
{
    ImGui::TableHeadersRow();
}

void igTableNextRow(int row_flags, float min_row_height)
{
    ImGui::TableNextRow(row_flags, min_row_height);
}

uint8_t igTableNextColumn(void)
{
    return ImGui::TableNextColumn() ? 1 : 0;
}

void igImage(uint64_t tex_id, float width, float height, float uv0_x, float uv0_y, float uv1_x, float uv1_y)
{
    ImGui::Image(ImTextureRef(static_cast<ImTextureID>(tex_id)), ImVec2(width, height), ImVec2(uv0_x, uv0_y), ImVec2(uv1_x, uv1_y));
}

void igShowDemoWindow(uint8_t* p_open)
{
    bool open = false;
    bool* open_ptr = nullptr;
    if (p_open)
    {
        open = *p_open != 0;
        open_ptr = &open;
    }
    ImGui::ShowDemoWindow(open_ptr);
    if (p_open)
        *p_open = open ? 1 : 0;
}

uint8_t igDrawData_GetValid(void* draw_data)
{
    const ImDrawData* data = draw_data_of(draw_data);
    return data && data->Valid ? 1 : 0;
}

int igDrawData_GetTotalVtxCount(void* draw_data)
{
    const ImDrawData* data = draw_data_of(draw_data);
    return data ? data->TotalVtxCount : 0;
}

int igDrawData_GetTotalIdxCount(void* draw_data)
{
    const ImDrawData* data = draw_data_of(draw_data);
    return data ? data->TotalIdxCount : 0;
}

int igDrawData_GetCmdListCount(void* draw_data)
{
    const ImDrawData* data = draw_data_of(draw_data);
    return data ? data->CmdLists.Size : 0;
}

void* igDrawData_GetCmdList(void* draw_data, int index)
{
    const ImDrawData* data = draw_data_of(draw_data);
    if (data == nullptr || index < 0 || index >= data->CmdLists.Size)
        return nullptr;
    return data->CmdLists[index];
}

void igDrawData_GetDisplayPos(void* draw_data, float* x, float* y)
{
    const ImDrawData* data = draw_data_of(draw_data);
    write_vec2(data ? data->DisplayPos : ImVec2(0.0f, 0.0f), x, y);
}

void igDrawData_GetDisplaySize(void* draw_data, float* x, float* y)
{
    const ImDrawData* data = draw_data_of(draw_data);
    write_vec2(data ? data->DisplaySize : ImVec2(0.0f, 0.0f), x, y);
}

void igDrawData_GetFramebufferScale(void* draw_data, float* x, float* y)
{
    const ImDrawData* data = draw_data_of(draw_data);
    write_vec2(data ? data->FramebufferScale : ImVec2(1.0f, 1.0f), x, y);
}

int igDrawData_GetTextureCount(void* draw_data)
{
    const ImDrawData* data = draw_data_of(draw_data);
    if (data == nullptr || data->Textures == nullptr)
        return 0;
    return data->Textures->Size;
}

void* igDrawData_GetTexture(void* draw_data, int index)
{
    const ImDrawData* data = draw_data_of(draw_data);
    if (data == nullptr || data->Textures == nullptr || index < 0 || index >= data->Textures->Size)
        return nullptr;
    return (*data->Textures)[index];
}

int igPlatformIO_GetTextureCount(void)
{
    return ImGui::GetPlatformIO().Textures.Size;
}

void* igPlatformIO_GetTexture(int index)
{
    ImVector<ImTextureData*>& textures = ImGui::GetPlatformIO().Textures;
    if (index < 0 || index >= textures.Size)
        return nullptr;
    return textures[index];
}

int igDrawList_GetCmdCount(void* draw_list)
{
    const ImDrawList* list = draw_list_of(draw_list);
    return list ? list->CmdBuffer.Size : 0;
}

int igDrawList_GetVtxCount(void* draw_list)
{
    const ImDrawList* list = draw_list_of(draw_list);
    return list ? list->VtxBuffer.Size : 0;
}

int igDrawList_GetIdxCount(void* draw_list)
{
    const ImDrawList* list = draw_list_of(draw_list);
    return list ? list->IdxBuffer.Size : 0;
}

void igDrawList_GetVtxBuffer(void* draw_list, void** data, int* count, int* stride)
{
    ImDrawList* list = draw_list_of(draw_list);
    if (data)
        *data = (list && list->VtxBuffer.Data) ? static_cast<void*>(list->VtxBuffer.Data) : nullptr;
    if (count)
        *count = list ? list->VtxBuffer.Size : 0;
    if (stride)
        *stride = static_cast<int>(sizeof(ImDrawVert));
}

void igDrawList_GetIdxBuffer(void* draw_list, void** data, int* count, int* stride)
{
    ImDrawList* list = draw_list_of(draw_list);
    if (data)
        *data = (list && list->IdxBuffer.Data) ? static_cast<void*>(list->IdxBuffer.Data) : nullptr;
    if (count)
        *count = list ? list->IdxBuffer.Size : 0;
    if (stride)
        *stride = static_cast<int>(sizeof(ImDrawIdx));
}

void igDrawCmd_GetClipRect(void* draw_list, int cmd_index, float* x1, float* y1, float* x2, float* y2)
{
    const ImDrawCmd* cmd = cmd_at(draw_list, cmd_index);
    const ImVec4 rect = cmd ? cmd->ClipRect : ImVec4(0.0f, 0.0f, 0.0f, 0.0f);
    if (x1)
        *x1 = rect.x;
    if (y1)
        *y1 = rect.y;
    if (x2)
        *x2 = rect.z;
    if (y2)
        *y2 = rect.w;
}

uint64_t igDrawCmd_GetTexID(void* draw_list, int cmd_index)
{
    const ImDrawCmd* cmd = cmd_at(draw_list, cmd_index);
    return cmd ? static_cast<uint64_t>(cmd->GetTexID()) : 0;
}

unsigned int igDrawCmd_GetVtxOffset(void* draw_list, int cmd_index)
{
    const ImDrawCmd* cmd = cmd_at(draw_list, cmd_index);
    return cmd ? cmd->VtxOffset : 0;
}

unsigned int igDrawCmd_GetIdxOffset(void* draw_list, int cmd_index)
{
    const ImDrawCmd* cmd = cmd_at(draw_list, cmd_index);
    return cmd ? cmd->IdxOffset : 0;
}

unsigned int igDrawCmd_GetElemCount(void* draw_list, int cmd_index)
{
    const ImDrawCmd* cmd = cmd_at(draw_list, cmd_index);
    return cmd ? cmd->ElemCount : 0;
}

uint8_t igDrawCmd_HasUserCallback(void* draw_list, int cmd_index)
{
    const ImDrawCmd* cmd = cmd_at(draw_list, cmd_index);
    return cmd && cmd->UserCallback != nullptr ? 1 : 0;
}

uint8_t igDrawCmd_IsResetRenderState(void* draw_list, int cmd_index)
{
    const ImDrawCmd* cmd = cmd_at(draw_list, cmd_index);
    if (cmd == nullptr || cmd->UserCallback == nullptr)
        return 0;
    return cmd->UserCallback == ImGui::GetPlatformIO().DrawCallback_ResetRenderState ? 1 : 0;
}

void igDrawCmd_InvokeUserCallback(void* draw_list, int cmd_index)
{
    const ImDrawCmd* cmd = cmd_at(draw_list, cmd_index);
    if (cmd == nullptr || cmd->UserCallback == nullptr)
        return;
    cmd->UserCallback(draw_list_of(draw_list), cmd);
}

int igTexture_GetStatus(void* tex)
{
    const ImTextureData* texture = texture_of(tex);
    return texture ? static_cast<int>(texture->Status) : 0;
}

void igTexture_SetStatus(void* tex, int status)
{
    ImTextureData* texture = texture_of(tex);
    if (texture)
        texture->SetStatus(static_cast<ImTextureStatus>(status));
}

uint64_t igTexture_GetTexID(void* tex)
{
    const ImTextureData* texture = texture_of(tex);
    return texture ? static_cast<uint64_t>(texture->GetTexID()) : 0;
}

void igTexture_SetTexID(void* tex, uint64_t tex_id)
{
    ImTextureData* texture = texture_of(tex);
    if (texture)
        texture->SetTexID(static_cast<ImTextureID>(tex_id));
}

int igTexture_GetFormat(void* tex)
{
    const ImTextureData* texture = texture_of(tex);
    return texture ? static_cast<int>(texture->Format) : 0;
}

int igTexture_GetWidth(void* tex)
{
    const ImTextureData* texture = texture_of(tex);
    return texture ? texture->Width : 0;
}

int igTexture_GetHeight(void* tex)
{
    const ImTextureData* texture = texture_of(tex);
    return texture ? texture->Height : 0;
}

int igTexture_GetBytesPerPixel(void* tex)
{
    const ImTextureData* texture = texture_of(tex);
    return texture ? texture->BytesPerPixel : 0;
}

void* igTexture_GetPixels(void* tex)
{
    ImTextureData* texture = texture_of(tex);
    return texture ? static_cast<void*>(texture->Pixels) : nullptr;
}

int igTexture_GetUnusedFrames(void* tex)
{
    const ImTextureData* texture = texture_of(tex);
    return texture ? texture->UnusedFrames : 0;
}

void igTexture_GetUpdateRect(void* tex, int* x, int* y, int* w, int* h)
{
    const ImTextureData* texture = texture_of(tex);
    const ImTextureRect rect = texture ? texture->UpdateRect : ImTextureRect();
    if (x)
        *x = rect.x;
    if (y)
        *y = rect.y;
    if (w)
        *w = rect.w;
    if (h)
        *h = rect.h;
}

void* igFontAtlas_GetTexData(void* atlas)
{
    auto* fonts = static_cast<ImFontAtlas*>(atlas);
    return fonts ? fonts->TexData : nullptr;
}

uint64_t igFontAtlas_GetTexID(void* atlas)
{
    auto* fonts = static_cast<ImFontAtlas*>(atlas);
    return fonts ? static_cast<uint64_t>(fonts->TexRef.GetTexID()) : 0;
}

int igDrawVert_Stride(void)
{
    return static_cast<int>(sizeof(ImDrawVert));
}

int igDrawIdx_Stride(void)
{
    return static_cast<int>(sizeof(ImDrawIdx));
}
