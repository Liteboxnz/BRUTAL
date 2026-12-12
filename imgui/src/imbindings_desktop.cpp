#include "imbindings_api.h"

#include "imgui.h"
#include "imgui_freetype.h"
#include "implot.h"

void* igFreeType_GetFontLoader(void)
{
    return const_cast<ImFontLoader*>(ImGuiFreeType::GetFontLoader());
}

void* ipCreateContext(void)
{
    return ImPlot::CreateContext();
}

void ipDestroyContext(void* ctx)
{
    ImPlot::DestroyContext(static_cast<ImPlotContext*>(ctx));
}

void ipSetImGuiContext(void* ctx)
{
    ImPlot::SetImGuiContext(static_cast<ImGuiContext*>(ctx));
}

uint8_t ipBeginPlot(const char* title, float width, float height, int flags)
{
    return ImPlot::BeginPlot(title, ImVec2(width, height), flags) ? 1 : 0;
}

void ipEndPlot(void)
{
    ImPlot::EndPlot();
}

void ipSetupAxis(int axis, const char* label, int flags)
{
    ImPlot::SetupAxis(axis, label, flags);
}

void ipSetupAxisLimits(int axis, double v_min, double v_max, int cond)
{
    ImPlot::SetupAxisLimits(axis, v_min, v_max, cond);
}

void ipPlotLine(const char* label, const float* values, int count, double xscale, double xstart, int flags, int offset)
{
    ImPlot::PlotLine<float>(label, values, count, xscale, xstart, flags, offset, static_cast<int>(sizeof(float)));
}
