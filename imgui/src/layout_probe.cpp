// Prints sizeof/alignof/offsetof for the Dear ImGui types a C# binding has to mirror.
// Linked against the static library so DebugCheckVersionAndDataLayout confirms the
// compiled objects match this translation unit's view of the headers.

#include "imgui.h"

#include <cstddef>
#include <cstdint>
#include <cstdio>
#include <cstdlib>

#ifdef _MSC_VER
#pragma warning(disable: 4127)
#endif

namespace
{

FILE* g_out = nullptr;
bool g_first_type = true;

void begin_type(const char* name, size_t size, size_t align)
{
    std::fprintf(g_out, "%s\n    \"%s\": {\"size\": %zu, \"align\": %zu, \"fields\": {",
        g_first_type ? "" : ",", name, size, align);
    g_first_type = false;
}

void field(bool& first, const char* name, size_t offset)
{
    std::fprintf(g_out, "%s\"%s\": %zu", first ? "" : ", ", name, offset);
    first = false;
}

void end_type()
{
    std::fprintf(g_out, "}}");
}

template <typename T>
void scalar_type(const char* name)
{
    begin_type(name, sizeof(T), alignof(T));
    end_type();
}

#define OPEN_FIELDS bool _field_first = true
#define FIELD(type_name, member) field(_field_first, #member, offsetof(type_name, member))

void write_report()
{
    std::fprintf(g_out, "{\n  \"imgui_version\": \"%s\",\n", IMGUI_VERSION);
#ifdef IMBIND_IMGUI_GIT
    std::fprintf(g_out, "  \"imgui_git\": \"%s\",\n", IMBIND_IMGUI_GIT);
#endif
#ifdef IMBIND_RID
    std::fprintf(g_out, "  \"rid\": \"%s\",\n", IMBIND_RID);
#endif
    std::fprintf(g_out,
        "  \"abi\": {\n"
        "    \"pointer\": %zu,\n"
        "    \"pointer_align\": %zu,\n"
        "    \"long\": %zu,\n"
        "    \"size_t\": %zu,\n"
        "    \"bool\": %zu,\n"
        "    \"wchar_t\": %zu,\n"
        "    \"long_long\": %zu,\n"
        "    \"long_long_align\": %zu,\n"
        "    \"char_signed\": %s\n"
        "  },\n"
        "  \"types\": {",
        sizeof(void*),
        alignof(void*),
        sizeof(long),
        sizeof(std::size_t),
        sizeof(bool),
        sizeof(wchar_t),
        sizeof(unsigned long long),
        alignof(unsigned long long),
        (static_cast<char>(-1) < 0) ? "true" : "false");

    scalar_type<ImVec2>("ImVec2");
    scalar_type<ImVec4>("ImVec4");
    scalar_type<ImDrawVert>("ImDrawVert");
    scalar_type<ImDrawIdx>("ImDrawIdx");
    scalar_type<ImTextureID>("ImTextureID");

    {
        begin_type("ImTextureRef", sizeof(ImTextureRef), alignof(ImTextureRef));
        OPEN_FIELDS;
        FIELD(ImTextureRef, _TexData);
        FIELD(ImTextureRef, _TexID);
        end_type();
    }
    {
        using Vector = ImVector<int>;
        begin_type("ImVector_int", sizeof(Vector), alignof(Vector));
        OPEN_FIELDS;
        FIELD(Vector, Size);
        FIELD(Vector, Capacity);
        FIELD(Vector, Data);
        end_type();
    }
    {
        begin_type("ImDrawCmd", sizeof(ImDrawCmd), alignof(ImDrawCmd));
        OPEN_FIELDS;
        FIELD(ImDrawCmd, ClipRect);
        FIELD(ImDrawCmd, TexRef);
        FIELD(ImDrawCmd, VtxOffset);
        FIELD(ImDrawCmd, IdxOffset);
        FIELD(ImDrawCmd, ElemCount);
        FIELD(ImDrawCmd, UserCallback);
        FIELD(ImDrawCmd, UserCallbackData);
        FIELD(ImDrawCmd, UserCallbackDataSize);
        FIELD(ImDrawCmd, UserCallbackDataOffset);
        end_type();
    }
    {
        begin_type("ImGuiKeyData", sizeof(ImGuiKeyData), alignof(ImGuiKeyData));
        OPEN_FIELDS;
        FIELD(ImGuiKeyData, Down);
        FIELD(ImGuiKeyData, DownDuration);
        FIELD(ImGuiKeyData, DownDurationPrev);
        FIELD(ImGuiKeyData, AnalogValue);
        end_type();
    }
    {
        begin_type("ImGuiStoragePair", sizeof(ImGuiStoragePair), alignof(ImGuiStoragePair));
        OPEN_FIELDS;
        FIELD(ImGuiStoragePair, key);
        FIELD(ImGuiStoragePair, val_i);
        FIELD(ImGuiStoragePair, val_p);
        end_type();
    }
    {
        begin_type("ImGuiPayload", sizeof(ImGuiPayload), alignof(ImGuiPayload));
        OPEN_FIELDS;
        FIELD(ImGuiPayload, Data);
        FIELD(ImGuiPayload, DataSize);
        FIELD(ImGuiPayload, DataType);
        FIELD(ImGuiPayload, Preview);
        FIELD(ImGuiPayload, Delivery);
        end_type();
    }
    {
        begin_type("ImGuiStyle", sizeof(ImGuiStyle), alignof(ImGuiStyle));
        OPEN_FIELDS;
        FIELD(ImGuiStyle, FontSizeBase);
        FIELD(ImGuiStyle, Colors);
        FIELD(ImGuiStyle, DockingNodeHasCloseButton);
        FIELD(ImGuiStyle, AntiAliasedLines);
        end_type();
    }
    {
        begin_type("ImGuiIO", sizeof(ImGuiIO), alignof(ImGuiIO));
        OPEN_FIELDS;
        FIELD(ImGuiIO, ConfigFlags);
        FIELD(ImGuiIO, IniFilename);
        FIELD(ImGuiIO, Fonts);
        FIELD(ImGuiIO, WantCaptureMouse);
        FIELD(ImGuiIO, MousePos);
        FIELD(ImGuiIO, InputQueueCharacters);
        end_type();
    }
    {
        begin_type("ImDrawData", sizeof(ImDrawData), alignof(ImDrawData));
        OPEN_FIELDS;
        FIELD(ImDrawData, Valid);
        FIELD(ImDrawData, TotalIdxCount);
        FIELD(ImDrawData, TotalVtxCount);
        FIELD(ImDrawData, CmdLists);
        FIELD(ImDrawData, DisplayPos);
        FIELD(ImDrawData, DisplaySize);
        FIELD(ImDrawData, FramebufferScale);
        FIELD(ImDrawData, Textures);
        end_type();
    }
    {
        begin_type("ImDrawList", sizeof(ImDrawList), alignof(ImDrawList));
        OPEN_FIELDS;
        FIELD(ImDrawList, CmdBuffer);
        FIELD(ImDrawList, IdxBuffer);
        FIELD(ImDrawList, VtxBuffer);
        end_type();
    }
    {
        begin_type("ImTextureData", sizeof(ImTextureData), alignof(ImTextureData));
        OPEN_FIELDS;
        FIELD(ImTextureData, Status);
        FIELD(ImTextureData, TexID);
        FIELD(ImTextureData, Format);
        FIELD(ImTextureData, Width);
        FIELD(ImTextureData, Height);
        FIELD(ImTextureData, BytesPerPixel);
        FIELD(ImTextureData, Pixels);
        FIELD(ImTextureData, UpdateRect);
        FIELD(ImTextureData, Updates);
        FIELD(ImTextureData, UnusedFrames);
        FIELD(ImTextureData, WantDestroyNextFrame);
        end_type();
    }

    std::fprintf(g_out, "\n  }\n}\n");
}

} // namespace

int main(int argc, char** argv)
{
    const bool layout_ok = ImGui::DebugCheckVersionAndDataLayout(
        IMGUI_VERSION,
        sizeof(ImGuiIO),
        sizeof(ImGuiStyle),
        sizeof(ImVec2),
        sizeof(ImVec4),
        sizeof(ImDrawVert),
        sizeof(ImDrawIdx));
    if (!layout_ok)
    {
        std::fprintf(stderr, "imgui static library layout does not match these headers\n");
        return 1;
    }

    // ImU64 is alignas-8 on every target we ship, including wasm32. ImTextureRef
    // depends on that. Fail the probe (and therefore the release) if it changes.
    static_assert(sizeof(ImTextureID) == 8, "ImTextureID must stay ImU64");
    static_assert(alignof(unsigned long long) == 8, "64-bit integers must stay 8-aligned");
    static_assert(sizeof(bool) == 1, "C++ bool must stay 1 byte");
    static_assert(sizeof(ImDrawVert) == 20, "default ImDrawVert is pos+uv+col = 20");
    static_assert(sizeof(ImDrawIdx) == 2, "default ImDrawIdx is unsigned short");

    if (argc > 1)
    {
        g_out = std::fopen(argv[1], "wb");
        if (g_out == nullptr)
        {
            std::perror(argv[1]);
            return 1;
        }
    }
    else
    {
        g_out = stdout;
    }

    write_report();

    if (g_out != stdout)
        std::fclose(g_out);
    return 0;
}
