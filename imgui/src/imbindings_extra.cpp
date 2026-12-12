#include "imbindings_api.h"

#include "imgui.h"
#include "imgui_internal.h"

#include <cstring>
#include <string>
#include <unordered_map>
#include <vector>

namespace
{

std::unordered_map<ImGuiIO*, std::string> g_renderer_names;
std::unordered_map<ImGuiIO*, std::string> g_platform_names;
std::vector<std::vector<ImWchar>> g_glyph_ranges;

using ViewportRenderFn = void (*)(void*);
ViewportRenderFn g_render_window = nullptr;

ImFontAtlas* atlas_of(void* atlas)
{
    return static_cast<ImFontAtlas*>(atlas);
}

ImDrawList* list_of(void* draw_list)
{
    return static_cast<ImDrawList*>(draw_list);
}

ImTextureData* texture_of(void* tex)
{
    return static_cast<ImTextureData*>(tex);
}

ImGuiViewport* viewport_of(void* viewport)
{
    return static_cast<ImGuiViewport*>(viewport);
}

void write_vec2(const ImVec2& value, float* x, float* y)
{
    if (x)
        *x = value.x;
    if (y)
        *y = value.y;
}

const ImWchar* copy_ranges(const uint32_t* ranges)
{
    if (ranges == nullptr)
        return nullptr;
    std::vector<ImWchar> copied;
    const uint32_t* cursor = ranges;
    while (*cursor != 0)
    {
        copied.push_back(static_cast<ImWchar>(cursor[0]));
        copied.push_back(static_cast<ImWchar>(cursor[1]));
        cursor += 2;
    }
    copied.push_back(0);
    g_glyph_ranges.push_back(std::move(copied));
    return g_glyph_ranges.back().data();
}

void set_owned_name(std::unordered_map<ImGuiIO*, std::string>& store, ImGuiIO* io, const char* name, const char*& slot)
{
    if (io == nullptr)
        return;
    if (name == nullptr)
    {
        store.erase(io);
        slot = nullptr;
        return;
    }
    std::string& stored = store[io];
    stored.assign(name);
    slot = stored.c_str();
}

void render_window_thunk(ImGuiViewport* viewport, void*)
{
    if (g_render_window != nullptr && viewport != nullptr)
        g_render_window(viewport);
}

} // namespace

void igFontAtlas_SetFontLoader(void* atlas, const void* font_loader)
{
    ImFontAtlas* fonts = atlas_of(atlas);
    if (fonts == nullptr)
        return;
    fonts->SetFontLoader(static_cast<const ImFontLoader*>(font_loader));
}

void* igFontAtlas_AddFontDefault(void* atlas)
{
    ImFontAtlas* fonts = atlas_of(atlas);
    return fonts ? fonts->AddFontDefault() : nullptr;
}

void* igFontAtlas_AddFontFromFileTTF(void* atlas, const char* filename, float size_pixels, const uint32_t* glyph_ranges)
{
    ImFontAtlas* fonts = atlas_of(atlas);
    if (fonts == nullptr || filename == nullptr)
        return nullptr;
    return fonts->AddFontFromFileTTF(filename, size_pixels, nullptr, copy_ranges(glyph_ranges));
}

unsigned int igGetID(const char* str_id)
{
    return ImGui::GetID(str_id);
}

void igDockSpace(unsigned int dockspace_id, float width, float height, int flags)
{
    ImGui::DockSpace(dockspace_id, ImVec2(width, height), flags);
}

void igDockBuilder_RemoveNode(unsigned int node_id)
{
    ImGui::DockBuilderRemoveNode(node_id);
}

unsigned int igDockBuilder_AddNode(unsigned int node_id, int flags)
{
    return ImGui::DockBuilderAddNode(node_id, flags);
}

void igDockBuilder_SetNodeSize(unsigned int node_id, float width, float height)
{
    ImGui::DockBuilderSetNodeSize(node_id, ImVec2(width, height));
}

unsigned int igDockBuilder_SplitNode(unsigned int node_id, int split_dir, float size_ratio, unsigned int* out_id_at_dir, unsigned int* out_id_opposite)
{
    ImGuiID at_dir = 0;
    ImGuiID opposite = 0;
    const ImGuiID parent = ImGui::DockBuilderSplitNode(node_id, static_cast<ImGuiDir>(split_dir), size_ratio, &at_dir, &opposite);
    if (out_id_at_dir)
        *out_id_at_dir = at_dir;
    if (out_id_opposite)
        *out_id_opposite = opposite;
    return parent;
}

void igDockBuilder_DockWindow(const char* window_name, unsigned int node_id)
{
    ImGui::DockBuilderDockWindow(window_name, node_id);
}

void igDockBuilder_Finish(unsigned int node_id)
{
    ImGui::DockBuilderFinish(node_id);
}

void* igGetWindowDrawList(void)
{
    return ImGui::GetWindowDrawList();
}

void igGetContentRegionAvail(float* x, float* y)
{
    write_vec2(ImGui::GetContentRegionAvail(), x, y);
}

void igGetCursorScreenPos(float* x, float* y)
{
    write_vec2(ImGui::GetCursorScreenPos(), x, y);
}

void* igGetMainViewport(void)
{
    return ImGui::GetMainViewport();
}

void igViewport_GetPos(void* viewport, float* x, float* y)
{
    const ImGuiViewport* view = viewport_of(viewport);
    write_vec2(view ? view->Pos : ImVec2(0.0f, 0.0f), x, y);
}

void igViewport_GetSize(void* viewport, float* x, float* y)
{
    const ImGuiViewport* view = viewport_of(viewport);
    write_vec2(view ? view->Size : ImVec2(0.0f, 0.0f), x, y);
}

void igViewport_GetWorkPos(void* viewport, float* x, float* y)
{
    const ImGuiViewport* view = viewport_of(viewport);
    write_vec2(view ? view->WorkPos : ImVec2(0.0f, 0.0f), x, y);
}

void igViewport_GetWorkSize(void* viewport, float* x, float* y)
{
    const ImGuiViewport* view = viewport_of(viewport);
    write_vec2(view ? view->WorkSize : ImVec2(0.0f, 0.0f), x, y);
}

unsigned int igViewport_GetID(void* viewport)
{
    const ImGuiViewport* view = viewport_of(viewport);
    return view ? view->ID : 0;
}

int igViewport_GetFlags(void* viewport)
{
    const ImGuiViewport* view = viewport_of(viewport);
    return view ? view->Flags : 0;
}

void* igViewport_GetDrawData(void* viewport)
{
    const ImGuiViewport* view = viewport_of(viewport);
    return view ? view->DrawData : nullptr;
}

void igIo_SetBackendRendererName(void* io, const char* name)
{
    ImGuiIO* pointer = static_cast<ImGuiIO*>(io);
    if (pointer == nullptr)
        return;
    set_owned_name(g_renderer_names, pointer, name, pointer->BackendRendererName);
}

void igIo_SetBackendPlatformName(void* io, const char* name)
{
    ImGuiIO* pointer = static_cast<ImGuiIO*>(io);
    if (pointer == nullptr)
        return;
    set_owned_name(g_platform_names, pointer, name, pointer->BackendPlatformName);
}

void igIo_SetBackendRendererUserData(void* io, void* data)
{
    ImGuiIO* pointer = static_cast<ImGuiIO*>(io);
    if (pointer)
        pointer->BackendRendererUserData = data;
}

void* igIo_GetBackendRendererUserData(void* io)
{
    const ImGuiIO* pointer = static_cast<ImGuiIO*>(io);
    return pointer ? pointer->BackendRendererUserData : nullptr;
}

void igIo_SetBackendPlatformUserData(void* io, void* data)
{
    ImGuiIO* pointer = static_cast<ImGuiIO*>(io);
    if (pointer)
        pointer->BackendPlatformUserData = data;
}

void* igIo_GetBackendPlatformUserData(void* io)
{
    const ImGuiIO* pointer = static_cast<ImGuiIO*>(io);
    return pointer ? pointer->BackendPlatformUserData : nullptr;
}

void igIo_AddMouseViewportEvent(void* io, unsigned int id)
{
    ImGuiIO* pointer = static_cast<ImGuiIO*>(io);
    if (pointer)
        pointer->AddMouseViewportEvent(id);
}

float igIo_GetMouseWheel(void* io)
{
    const ImGuiIO* pointer = static_cast<ImGuiIO*>(io);
    return pointer ? pointer->MouseWheel : 0.0f;
}

void igIo_GetMouseDelta(void* io, float* x, float* y)
{
    const ImGuiIO* pointer = static_cast<ImGuiIO*>(io);
    write_vec2(pointer ? pointer->MouseDelta : ImVec2(0.0f, 0.0f), x, y);
}

int igGetMouseCursor(void)
{
    return ImGui::GetMouseCursor();
}

int igGetFrameCount(void)
{
    return ImGui::GetFrameCount();
}

void igDestroyPlatformWindows(void)
{
    ImGui::DestroyPlatformWindows();
}

void igPlatformIO_SetRendererRenderWindow(void* fn)
{
    g_render_window = reinterpret_cast<ViewportRenderFn>(fn);
    ImGui::GetPlatformIO().Renderer_RenderWindow = fn ? render_window_thunk : nullptr;
}

int igTexture_GetUpdateCount(void* tex)
{
    const ImTextureData* texture = texture_of(tex);
    return texture ? texture->Updates.Size : 0;
}

void igTexture_GetUpdate(void* tex, int index, int* x, int* y, int* w, int* h)
{
    const ImTextureData* texture = texture_of(tex);
    const ImTextureRect rect = (texture && index >= 0 && index < texture->Updates.Size) ? texture->Updates[index] : ImTextureRect();
    if (x)
        *x = rect.x;
    if (y)
        *y = rect.y;
    if (w)
        *w = rect.w;
    if (h)
        *h = rect.h;
}

void* igTexture_GetPixelsAt(void* tex, int x, int y)
{
    ImTextureData* texture = texture_of(tex);
    return texture ? texture->GetPixelsAt(x, y) : nullptr;
}

int igTexture_GetRefCount(void* tex)
{
    const ImTextureData* texture = texture_of(tex);
    return texture ? texture->RefCount : 0;
}

void igDrawList_AddLine(void* draw_list, float x1, float y1, float x2, float y2, unsigned int color, float thickness)
{
    ImDrawList* list = list_of(draw_list);
    if (list)
        list->AddLine(ImVec2(x1, y1), ImVec2(x2, y2), color, thickness);
}

void igDrawList_AddRect(void* draw_list, float x1, float y1, float x2, float y2, unsigned int color, float rounding, int flags, float thickness)
{
    ImDrawList* list = list_of(draw_list);
    if (list)
        list->AddRect(ImVec2(x1, y1), ImVec2(x2, y2), color, rounding, flags, thickness);
}

void igDrawList_AddRectFilled(void* draw_list, float x1, float y1, float x2, float y2, unsigned int color, float rounding, int flags)
{
    ImDrawList* list = list_of(draw_list);
    if (list)
        list->AddRectFilled(ImVec2(x1, y1), ImVec2(x2, y2), color, rounding, flags);
}

void igDrawList_AddText(void* draw_list, float x, float y, unsigned int color, const char* text, const char* text_end)
{
    ImDrawList* list = list_of(draw_list);
    if (list && text)
        list->AddText(ImVec2(x, y), color, text, text_end);
}

void igDrawList_AddCircle(void* draw_list, float x, float y, float radius, unsigned int color, int segments, float thickness)
{
    ImDrawList* list = list_of(draw_list);
    if (list)
        list->AddCircle(ImVec2(x, y), radius, color, segments, thickness);
}

void igDrawList_AddCircleFilled(void* draw_list, float x, float y, float radius, unsigned int color, int segments)
{
    ImDrawList* list = list_of(draw_list);
    if (list)
        list->AddCircleFilled(ImVec2(x, y), radius, color, segments);
}

void igDrawList_AddTriangleFilled(void* draw_list, float ax, float ay, float bx, float by, float cx, float cy, unsigned int color)
{
    ImDrawList* list = list_of(draw_list);
    if (list)
        list->AddTriangleFilled(ImVec2(ax, ay), ImVec2(bx, by), ImVec2(cx, cy), color);
}

void igDrawList_AddPolyline(void* draw_list, const float* points, int point_count, unsigned int color, int flags, float thickness)
{
    ImDrawList* list = list_of(draw_list);
    if (list == nullptr || points == nullptr || point_count <= 0)
        return;
    std::vector<ImVec2> converted(static_cast<size_t>(point_count));
    for (int i = 0; i < point_count; i++)
        converted[static_cast<size_t>(i)] = ImVec2(points[i * 2], points[i * 2 + 1]);
    list->AddPolyline(converted.data(), point_count, color, flags, thickness);
}

void igDrawList_AddConvexPolyFilled(void* draw_list, const float* points, int point_count, unsigned int color)
{
    ImDrawList* list = list_of(draw_list);
    if (list == nullptr || points == nullptr || point_count <= 0)
        return;
    std::vector<ImVec2> converted(static_cast<size_t>(point_count));
    for (int i = 0; i < point_count; i++)
        converted[static_cast<size_t>(i)] = ImVec2(points[i * 2], points[i * 2 + 1]);
    list->AddConvexPolyFilled(converted.data(), point_count, color);
}

void igDrawList_AddImage(void* draw_list, uint64_t tex_id, float x1, float y1, float x2, float y2, float uv0_x, float uv0_y, float uv1_x, float uv1_y, unsigned int color)
{
    ImDrawList* list = list_of(draw_list);
    if (list)
        list->AddImage(ImTextureRef(static_cast<ImTextureID>(tex_id)), ImVec2(x1, y1), ImVec2(x2, y2), ImVec2(uv0_x, uv0_y), ImVec2(uv1_x, uv1_y), color);
}

void igDrawList_PushClipRect(void* draw_list, float x1, float y1, float x2, float y2, int intersect)
{
    ImDrawList* list = list_of(draw_list);
    if (list)
        list->PushClipRect(ImVec2(x1, y1), ImVec2(x2, y2), intersect != 0);
}

void igDrawList_PopClipRect(void* draw_list)
{
    ImDrawList* list = list_of(draw_list);
    if (list)
        list->PopClipRect();
}

void igDrawList_PathArcTo(void* draw_list, float x, float y, float radius, float a_min, float a_max, int segments)
{
    ImDrawList* list = list_of(draw_list);
    if (list)
        list->PathArcTo(ImVec2(x, y), radius, a_min, a_max, segments);
}

void igDrawList_PathStroke(void* draw_list, unsigned int color, int flags, float thickness)
{
    ImDrawList* list = list_of(draw_list);
    if (list)
        list->PathStroke(color, flags, thickness);
}

void igDrawList_ChannelsSplit(void* draw_list, int count)
{
    ImDrawList* list = list_of(draw_list);
    if (list)
        list->ChannelsSplit(count);
}

void igDrawList_ChannelsSetCurrent(void* draw_list, int channel)
{
    ImDrawList* list = list_of(draw_list);
    if (list)
        list->ChannelsSetCurrent(channel);
}

void igDrawList_ChannelsMerge(void* draw_list)
{
    ImDrawList* list = list_of(draw_list);
    if (list)
        list->ChannelsMerge();
}

int igDrawList_GetChannelCount(void* draw_list)
{
    ImDrawList* list = list_of(draw_list);
    return list ? list->_Splitter._Count : 0;
}

void igDrawList_GrowChannels(void* draw_list, int num_channels)
{
    ImDrawList* list = list_of(draw_list);
    if (!list || num_channels <= 0)
        return;

    ImDrawListSplitter& splitter = list->_Splitter;
    if (splitter._Count <= 1)
    {
        splitter.Split(list, num_channels + 1);
        return;
    }

    int old_capacity = splitter._Channels.Size;
    int old_count = splitter._Count;
    int requested = old_count + num_channels;
    if (old_capacity < requested)
        splitter._Channels.resize(requested);
    splitter._Count = requested;

    for (int i = old_count; i < requested; i++)
    {
        if (i < old_capacity)
        {
            splitter._Channels[i]._CmdBuffer.resize(0);
            splitter._Channels[i]._IdxBuffer.resize(0);
        }

        ImDrawCmd cmd;
        cmd.ClipRect = list->_CmdHeader.ClipRect;
        cmd.TexRef = list->_CmdHeader.TexRef;
        cmd.VtxOffset = list->_CmdHeader.VtxOffset;
        splitter._Channels[i]._CmdBuffer.push_back(cmd);
    }
}

void igDrawList_SwapChannels(void* draw_list, int lhs_idx, int rhs_idx)
{
    ImDrawList* list = list_of(draw_list);
    if (!list || lhs_idx == rhs_idx)
        return;

    ImDrawListSplitter& splitter = list->_Splitter;
    if (lhs_idx < 0 || rhs_idx < 0 || lhs_idx >= splitter._Count || rhs_idx >= splitter._Count)
        return;

    splitter._Channels[lhs_idx]._CmdBuffer.swap(splitter._Channels[rhs_idx]._CmdBuffer);
    splitter._Channels[lhs_idx]._IdxBuffer.swap(splitter._Channels[rhs_idx]._IdxBuffer);
    if (splitter._Current == lhs_idx)
        splitter._Current = rhs_idx;
    else if (splitter._Current == rhs_idx)
        splitter._Current = lhs_idx;
}

void* igDrawList_GetOwnerWindow(void* draw_list)
{
    ImDrawList* list = list_of(draw_list);
    if (!list || list->_OwnerName == nullptr)
        return nullptr;
    return ImGui::FindWindowByName(list->_OwnerName);
}

void igDrawList_AddQuad(void* draw_list, float ax, float ay, float bx, float by, float cx, float cy, float dx, float dy, unsigned int color, float thickness)
{
    ImDrawList* list = list_of(draw_list);
    if (list)
        list->AddQuad(ImVec2(ax, ay), ImVec2(bx, by), ImVec2(cx, cy), ImVec2(dx, dy), color, thickness);
}

void igDrawList_AddQuadFilled(void* draw_list, float ax, float ay, float bx, float by, float cx, float cy, float dx, float dy, unsigned int color)
{
    ImDrawList* list = list_of(draw_list);
    if (list)
        list->AddQuadFilled(ImVec2(ax, ay), ImVec2(bx, by), ImVec2(cx, cy), ImVec2(dx, dy), color);
}

void igDrawList_AddTriangle(void* draw_list, float ax, float ay, float bx, float by, float cx, float cy, unsigned int color, float thickness)
{
    ImDrawList* list = list_of(draw_list);
    if (list)
        list->AddTriangle(ImVec2(ax, ay), ImVec2(bx, by), ImVec2(cx, cy), color, thickness);
}

void igDrawList_AddBezierCubic(void* draw_list, float x1, float y1, float x2, float y2, float x3, float y3, float x4, float y4, unsigned int color, float thickness, int num_segments)
{
    ImDrawList* list = list_of(draw_list);
    if (list)
        list->AddBezierCubic(ImVec2(x1, y1), ImVec2(x2, y2), ImVec2(x3, y3), ImVec2(x4, y4), color, thickness, num_segments);
}

void igSetNextWindowPos(float x, float y, int cond)
{
    ImGui::SetNextWindowPos(ImVec2(x, y), cond);
}

void igPushStyleColor(int idx, unsigned int col)
{
    ImGui::PushStyleColor(idx, col);
}

void igPopStyleColor(int count)
{
    ImGui::PopStyleColor(count);
}

void igPushStyleVarFloat(int idx, float value)
{
    ImGui::PushStyleVar(idx, value);
}

void igPushStyleVarVec2(int idx, float x, float y)
{
    ImGui::PushStyleVar(idx, ImVec2(x, y));
}

void igPopStyleVar(int count)
{
    ImGui::PopStyleVar(count);
}

int igBeginChild(const char* str_id, float width, float height, int child_flags, int window_flags)
{
    return ImGui::BeginChild(str_id, ImVec2(width, height), child_flags, window_flags) ? 1 : 0;
}

void igEndChild(void)
{
    ImGui::EndChild();
}

void igBeginGroup(void)
{
    ImGui::BeginGroup();
}

void igEndGroup(void)
{
    ImGui::EndGroup();
}

void igPushIDStr(const char* str_id)
{
    ImGui::PushID(str_id);
}

void igPushIDInt(int id)
{
    ImGui::PushID(id);
}

void igPopID(void)
{
    ImGui::PopID();
}

void igSetCursorPos(float x, float y)
{
    ImGui::SetCursorPos(ImVec2(x, y));
}

void igSetCursorScreenPos(float x, float y)
{
    ImGui::SetCursorScreenPos(ImVec2(x, y));
}

void igGetWindowSize(float* x, float* y)
{
    write_vec2(ImGui::GetWindowSize(), x, y);
}

void igGetMousePos(float* x, float* y)
{
    write_vec2(ImGui::GetMousePos(), x, y);
}

void igGetItemRectMin(float* x, float* y)
{
    write_vec2(ImGui::GetItemRectMin(), x, y);
}

void igGetItemRectMax(float* x, float* y)
{
    write_vec2(ImGui::GetItemRectMax(), x, y);
}

int igIsWindowHovered(int flags)
{
    return ImGui::IsWindowHovered(flags) ? 1 : 0;
}

int igIsWindowFocused(int flags)
{
    return ImGui::IsWindowFocused(flags) ? 1 : 0;
}

int igIsMouseClicked(int button, int repeat)
{
    return ImGui::IsMouseClicked(button, repeat != 0) ? 1 : 0;
}

int igIsMouseReleased(int button)
{
    return ImGui::IsMouseReleased(button) ? 1 : 0;
}

int igIsMouseDown(int button)
{
    return ImGui::IsMouseDown(button) ? 1 : 0;
}

int igIsMouseDragging(int button, float lock_threshold)
{
    return ImGui::IsMouseDragging(button, lock_threshold) ? 1 : 0;
}

int igIsMouseHoveringRect(float x1, float y1, float x2, float y2, int clip)
{
    return ImGui::IsMouseHoveringRect(ImVec2(x1, y1), ImVec2(x2, y2), clip != 0) ? 1 : 0;
}

int igIsAnyItemHovered(void)
{
    return ImGui::IsAnyItemHovered() ? 1 : 0;
}

int igIsAnyItemActive(void)
{
    return ImGui::IsAnyItemActive() ? 1 : 0;
}

int igIsItemActive(void)
{
    return ImGui::IsItemActive() ? 1 : 0;
}

int igIsKeyPressed(int key, int repeat)
{
    return ImGui::IsKeyPressed((ImGuiKey)key, repeat != 0) ? 1 : 0;
}

void igSetNextFrameWantCaptureMouse(int want)
{
    ImGui::SetNextFrameWantCaptureMouse(want != 0);
}

void igSetNextItemWidth(float width)
{
    ImGui::SetNextItemWidth(width);
}

unsigned int igColorConvertFloat4ToU32(float r, float g, float b, float a)
{
    return ImGui::ColorConvertFloat4ToU32(ImVec4(r, g, b, a));
}

unsigned int igGetIDWithSeedStr(const char* str_id, unsigned int seed)
{
    if (str_id == nullptr)
        return seed;
    const char* end = str_id + strlen(str_id);
    return ImGui::GetIDWithSeed(str_id, end, seed);
}

unsigned int igGetIDWithSeedInt(int n, unsigned int seed)
{
    return ImGui::GetIDWithSeed(n, seed);
}

int igItemAdd(float x1, float y1, float x2, float y2, unsigned int id)
{
    return ImGui::ItemAdd(ImRect(ImVec2(x1, y1), ImVec2(x2, y2)), id) ? 1 : 0;
}

unsigned int igGetActiveId(void)
{
    ImGuiContext* ctx = ImGui::GetCurrentContext();
    return ctx ? ctx->ActiveId : 0;
}

void* igGetHoveredWindow(void)
{
    ImGuiContext* ctx = ImGui::GetCurrentContext();
    return ctx ? ctx->HoveredWindow : nullptr;
}

void igWindow_GetInnerRect(void* window, float* x1, float* y1, float* x2, float* y2)
{
    ImGuiWindow* item = static_cast<ImGuiWindow*>(window);
    if (!item)
    {
        write_vec2(ImVec2(0.f, 0.f), x1, y1);
        write_vec2(ImVec2(0.f, 0.f), x2, y2);
        return;
    }

    write_vec2(item->InnerRect.Min, x1, y1);
    write_vec2(item->InnerRect.Max, x2, y2);
}

int igIo_GetMouseDown(void* io, int button)
{
    ImGuiIO* input = static_cast<ImGuiIO*>(io);
    if (!input || button < 0 || button >= IM_ARRAYSIZE(input->MouseDown))
        return 0;
    return input->MouseDown[button] ? 1 : 0;
}

int igIo_GetKeyCtrl(void* io)
{
    ImGuiIO* input = static_cast<ImGuiIO*>(io);
    return input && input->KeyCtrl ? 1 : 0;
}

float igIo_GetMouseDragMaxDistanceSqr(void* io, int button)
{
    ImGuiIO* input = static_cast<ImGuiIO*>(io);
    if (!input || button < 0 || button >= IM_ARRAYSIZE(input->MouseDragMaxDistanceSqr))
        return 0.f;
    return input->MouseDragMaxDistanceSqr[button];
}

void igStyleColorsDark(void)
{
    ImGui::StyleColorsDark();
}

static float* style_float(ImGuiStyle& style, int field)
{
    switch (field)
    {
    case 0: return &style.WindowRounding;
    case 1: return &style.ChildRounding;
    case 2: return &style.PopupRounding;
    case 3: return &style.FrameRounding;
    case 4: return &style.GrabRounding;
    case 5: return &style.TabRounding;
    case 6: return &style.ScrollbarRounding;
    case 7: return &style.WindowBorderSize;
    default: return nullptr;
    }
}

static ImVec2* style_vec2(ImGuiStyle& style, int field)
{
    switch (field)
    {
    case 0: return &style.FramePadding;
    case 1: return &style.ItemSpacing;
    default: return nullptr;
    }
}

void igStyle_SetFloat(int field, float value)
{
    if (float* slot = style_float(ImGui::GetStyle(), field))
        *slot = value;
}

float igStyle_GetFloat(int field)
{
    float* slot = style_float(ImGui::GetStyle(), field);
    return slot ? *slot : 0.f;
}

void igStyle_SetVec2(int field, float x, float y)
{
    if (ImVec2* slot = style_vec2(ImGui::GetStyle(), field))
        *slot = ImVec2(x, y);
}

void igStyle_GetVec2(int field, float* x, float* y)
{
    ImVec2* slot = style_vec2(ImGui::GetStyle(), field);
    write_vec2(slot ? *slot : ImVec2(0.f, 0.f), x, y);
}

void igStyle_SetColor(int index, float r, float g, float b, float a)
{
    ImGuiStyle& style = ImGui::GetStyle();
    if (index >= 0 && index < ImGuiCol_COUNT)
        style.Colors[index] = ImVec4(r, g, b, a);
}

void igStyle_GetColor(int index, float* r, float* g, float* b, float* a)
{
    ImVec4 color(0.f, 0.f, 0.f, 0.f);
    if (index >= 0 && index < ImGuiCol_COUNT)
        color = ImGui::GetStyle().Colors[index];
    if (r) *r = color.x;
    if (g) *g = color.y;
    if (b) *b = color.z;
    if (a) *a = color.w;
}

void igTextDisabled(const char* text) { ImGui::TextDisabled("%s", text ? text : ""); }
void igTextWrapped(const char* text) { ImGui::TextWrapped("%s", text ? text : ""); }
void igLabelText(const char* label, const char* text) { ImGui::LabelText(label ? label : "", "%s", text ? text : ""); }
void igSeparator(void) { ImGui::Separator(); }
void igSpacing(void) { ImGui::Spacing(); }
void igDummy(float x, float y) { ImGui::Dummy(ImVec2(x, y)); }
float igGetFrameHeight(void) { return ImGui::GetFrameHeight(); }
float igGetFrameHeightWithSpacing(void) { return ImGui::GetFrameHeightWithSpacing(); }
float igGetCursorPosX(void) { return ImGui::GetCursorPosX(); }
void igSetCursorPosX(float x) { ImGui::SetCursorPosX(x); }
float igGetWindowWidth(void) { return ImGui::GetWindowWidth(); }
void igCalcTextSize(const char* text, float* x, float* y) { write_vec2(ImGui::CalcTextSize(text ? text : ""), x, y); }
void igSetWindowFocus(const char* name) { ImGui::SetWindowFocus(name); }
void igSetItemTooltip(const char* text) { ImGui::SetItemTooltip("%s", text ? text : ""); }
void igSetNextWindowViewport(unsigned int id) { ImGui::SetNextWindowViewport(id); }
int igIsItemHovered(int flags) { return ImGui::IsItemHovered((ImGuiHoveredFlags)flags) ? 1 : 0; }
int igIsItemClicked(int button) { return ImGui::IsItemClicked((ImGuiMouseButton)button) ? 1 : 0; }
int igIsItemDeactivatedAfterEdit(void) { return ImGui::IsItemDeactivatedAfterEdit() ? 1 : 0; }
int igIsItemToggledOpen(void) { return ImGui::IsItemToggledOpen() ? 1 : 0; }
int igIsKeyDown(int key) { return ImGui::IsKeyDown((ImGuiKey)key) ? 1 : 0; }
int igIsMouseDoubleClicked(int button) { return ImGui::IsMouseDoubleClicked((ImGuiMouseButton)button) ? 1 : 0; }
void igSetMouseCursor(int cursor) { ImGui::SetMouseCursor((ImGuiMouseCursor)cursor); }
int igBeginMenuBar(void) { return ImGui::BeginMenuBar() ? 1 : 0; }
void igEndMenuBar(void) { ImGui::EndMenuBar(); }
int igBeginMenu(const char* label, int enabled) { return ImGui::BeginMenu(label ? label : "", enabled != 0) ? 1 : 0; }
void igEndMenu(void) { ImGui::EndMenu(); }
int igMenuItem(const char* label, const char* shortcut, int selected, int enabled)
{
    return ImGui::MenuItem(label ? label : "", shortcut, selected != 0, enabled != 0) ? 1 : 0;
}
void igBeginDisabled(int disabled) { ImGui::BeginDisabled(disabled != 0); }
void igEndDisabled(void) { ImGui::EndDisabled(); }
void igOpenPopup(const char* id, int flags) { ImGui::OpenPopup(id ? id : "", (ImGuiPopupFlags)flags); }
int igBeginPopup(const char* id, int flags) { return ImGui::BeginPopup(id ? id : "", (ImGuiWindowFlags)flags) ? 1 : 0; }
int igBeginPopupContextItem(const char* id, int flags) { return ImGui::BeginPopupContextItem(id, (ImGuiPopupFlags)flags) ? 1 : 0; }
void igEndPopup(void) { ImGui::EndPopup(); }
int igCheckbox(const char* label, uint8_t* value)
{
    bool flag = value && *value != 0;
    int changed = ImGui::Checkbox(label ? label : "", &flag) ? 1 : 0;
    if (value)
        *value = flag ? 1 : 0;
    return changed;
}
int igSelectable(const char* label, int selected, int flags, float width, float height)
{
    return ImGui::Selectable(label ? label : "", selected != 0, (ImGuiSelectableFlags)flags, ImVec2(width, height)) ? 1 : 0;
}
int igDragFloat(const char* label, float* value, float speed, float v_min, float v_max, const char* format)
{
    return ImGui::DragFloat(label ? label : "", value, speed, v_min, v_max, format) ? 1 : 0;
}
int igDragFloatN(const char* label, float* value, int components, float speed, float v_min, float v_max, const char* format)
{
    const char* name = label ? label : "";
    if (components == 2)
        return ImGui::DragFloat2(name, value, speed, v_min, v_max, format) ? 1 : 0;
    if (components == 3)
        return ImGui::DragFloat3(name, value, speed, v_min, v_max, format) ? 1 : 0;
    return ImGui::DragFloat4(name, value, speed, v_min, v_max, format) ? 1 : 0;
}
int igDragInt(const char* label, int* value, float speed, int v_min, int v_max)
{
    return ImGui::DragInt(label ? label : "", value, speed, v_min, v_max) ? 1 : 0;
}
int igColorEdit3(const char* label, float* color) { return ImGui::ColorEdit3(label ? label : "", color) ? 1 : 0; }
int igColorEdit4(const char* label, float* color) { return ImGui::ColorEdit4(label ? label : "", color) ? 1 : 0; }
int igCombo(const char* label, int* current, const char* items)
{
    return ImGui::Combo(label ? label : "", current, items ? items : "") ? 1 : 0;
}
int igBeginCombo(const char* label, const char* preview, int flags)
{
    return ImGui::BeginCombo(label ? label : "", preview ? preview : "", (ImGuiComboFlags)flags) ? 1 : 0;
}
void igEndCombo(void) { ImGui::EndCombo(); }
int igInputTextMultiline(const char* label, char* buffer, int buffer_size, float width, float height)
{
    return ImGui::InputTextMultiline(label ? label : "", buffer, (size_t)buffer_size, ImVec2(width, height)) ? 1 : 0;
}
int igInvisibleButton(const char* id, float width, float height)
{
    return ImGui::InvisibleButton(id ? id : "", ImVec2(width, height)) ? 1 : 0;
}
void igPushFont(void* font, float size) { ImGui::PushFont(static_cast<ImFont*>(font), size); }
void igPopFont(void) { ImGui::PopFont(); }
void* igGetFont(void) { return ImGui::GetFont(); }
float igGetFontSize(void) { return ImGui::GetFontSize(); }
void igPushItemWidth(float width) { ImGui::PushItemWidth(width); }
void igPopItemWidth(void) { ImGui::PopItemWidth(); }
void igPushTextWrapPos(float x) { ImGui::PushTextWrapPos(x); }
void igPopTextWrapPos(void) { ImGui::PopTextWrapPos(); }
void igSetItemDefaultFocus(void) { ImGui::SetItemDefaultFocus(); }
void igSetNextItemOpen(int is_open, int cond) { ImGui::SetNextItemOpen(is_open != 0, (ImGuiCond)cond); }
unsigned int igGetColorU32Col(int idx, float alpha_mul) { return ImGui::GetColorU32((ImGuiCol)idx, alpha_mul); }
unsigned int igGetColorU32Vec4(float r, float g, float b, float a) { return ImGui::GetColorU32(ImVec4(r, g, b, a)); }
void igImageTexture(uint64_t tex_id, float width, float height, float uv0_x, float uv0_y, float uv1_x, float uv1_y)
{
    ImGui::Image(ImTextureRef((ImTextureID)tex_id), ImVec2(width, height), ImVec2(uv0_x, uv0_y), ImVec2(uv1_x, uv1_y));
}
void igImageWithBg(uint64_t tex_id, float width, float height, float uv0_x, float uv0_y, float uv1_x, float uv1_y, float bg_r, float bg_g, float bg_b, float bg_a, float tint_r, float tint_g, float tint_b, float tint_a)
{
    ImGui::ImageWithBg(ImTextureRef((ImTextureID)tex_id), ImVec2(width, height), ImVec2(uv0_x, uv0_y), ImVec2(uv1_x, uv1_y), ImVec4(bg_r, bg_g, bg_b, bg_a), ImVec4(tint_r, tint_g, tint_b, tint_a));
}
void igTableSetupScrollFreeze(int cols, int rows) { ImGui::TableSetupScrollFreeze(cols, rows); }
int igBeginDragDropSource(int flags) { return ImGui::BeginDragDropSource((ImGuiDragDropFlags)flags) ? 1 : 0; }
int igSetDragDropPayload(const char* type, const void* data, int size)
{
    return ImGui::SetDragDropPayload(type ? type : "", data, (size_t)size) ? 1 : 0;
}
void igEndDragDropSource(void) { ImGui::EndDragDropSource(); }
int igBeginDragDropTarget(void) { return ImGui::BeginDragDropTarget() ? 1 : 0; }
void* igAcceptDragDropPayload(const char* type, int flags)
{
    return (void*)ImGui::AcceptDragDropPayload(type ? type : "", (ImGuiDragDropFlags)flags);
}
void* igGetDragDropPayload(void) { return (void*)ImGui::GetDragDropPayload(); }
void igEndDragDropTarget(void) { ImGui::EndDragDropTarget(); }
int igPayload_IsDataType(void* payload, const char* type)
{
    return payload && static_cast<ImGuiPayload*>(payload)->IsDataType(type ? type : "") ? 1 : 0;
}
int igPayload_IsDelivery(void* payload)
{
    return payload && static_cast<ImGuiPayload*>(payload)->IsDelivery() ? 1 : 0;
}
int igPayload_GetDataSize(void* payload)
{
    return payload ? static_cast<ImGuiPayload*>(payload)->DataSize : 0;
}
void* igPayload_GetData(void* payload)
{
    return payload ? static_cast<ImGuiPayload*>(payload)->Data : nullptr;
}
const char* igFont_GetDebugName(void* font)
{
    return font ? static_cast<ImFont*>(font)->GetDebugName() : "";
}
int igIo_GetKeyAlt(void* io)
{
    ImGuiIO* input = static_cast<ImGuiIO*>(io);
    return input && input->KeyAlt ? 1 : 0;
}
int igIo_GetKeyShift(void* io)
{
    ImGuiIO* input = static_cast<ImGuiIO*>(io);
    return input && input->KeyShift ? 1 : 0;
}
int igIo_GetWantTextInput(void* io)
{
    ImGuiIO* input = static_cast<ImGuiIO*>(io);
    return input && input->WantTextInput ? 1 : 0;
}
void igDrawList_AddRectFilledMultiColor(void* draw_list, float x1, float y1, float x2, float y2, unsigned int ul, unsigned int ur, unsigned int br, unsigned int bl)
{
    list_of(draw_list)->AddRectFilledMultiColor(ImVec2(x1, y1), ImVec2(x2, y2), ul, ur, br, bl);
}
void igDrawList_AddImageQuad(void* draw_list, uint64_t tex_id, const float* pos, const float* uv, unsigned int color)
{
    list_of(draw_list)->AddImageQuad(
        ImTextureRef((ImTextureID)tex_id),
        ImVec2(pos[0], pos[1]), ImVec2(pos[2], pos[3]), ImVec2(pos[4], pos[5]), ImVec2(pos[6], pos[7]),
        ImVec2(uv[0], uv[1]), ImVec2(uv[2], uv[3]), ImVec2(uv[4], uv[5]), ImVec2(uv[6], uv[7]),
        color);
}
void igDrawList_AddTextFont(void* draw_list, void* font, float font_size, float x, float y, unsigned int color, const char* text, float wrap_width, const float* clip)
{
    ImVec4 clipRect;
    const ImVec4* clipPtr = nullptr;
    if (clip)
    {
        clipRect = ImVec4(clip[0], clip[1], clip[2], clip[3]);
        clipPtr = &clipRect;
    }
    list_of(draw_list)->AddText(static_cast<ImFont*>(font), font_size, ImVec2(x, y), color, text ? text : "", nullptr, wrap_width, clipPtr);
}
