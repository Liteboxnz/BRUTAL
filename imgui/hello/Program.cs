using System.Runtime.InteropServices;
using Brutal.ImGuiApi;

// Headless frame, same calls a desktop or browser-wasm host would make.
// There is no window: DisplaySize tells Dear ImGui how big the screen is.
var context = ImGui.CreateContext();
try
{
    var io = ImGui.GetIO();
    io.IniFilename = "imgui.ini";
    if (io.IniFilename != "imgui.ini")
        return 1;
    io.IniFilename = null;
    io.DisplaySize = new Vec2(800, 600);
    io.DisplayFramebufferScale = new Vec2(2, 2);
    io.DeltaTime = 1f / 60f;
    io.BackendFlags |= ImGuiBackendFlags.RendererHasVtxOffset | ImGuiBackendFlags.RendererHasTextures;

    var clicks = 0;
    var value = 0.5f;
    var text = "hi";
    var demo = true;

    for (var frame = 0; frame < 2; frame++)
    {
        ImGui.SetNextWindowSize(new Vec2(400, 200), ImGuiCond.Always);
        ImGui.NewFrame();
        if (ImGui.Begin("Hello ImGui"u8))
        {
            ImGui.Text("Hello from Dear ImGui!"u8);
            if (ImGui.Button("Click me"u8))
                clicks++;
            ImGui.SameLine();
            ImGui.Text($"Clicked {clicks} times");
            ImGui.SliderFloat("Value"u8, ref value, 0f, 1f);
            ImGui.InputText("Name"u8, ref text);
            if (ImGui.TreeNode("Tree"u8))
            {
                ImGui.Text("leaf"u8);
                ImGui.TreePop();
            }

            if (ImGui.BeginTable("grid"u8, 2, ImGuiTableFlags.Borders))
            {
                ImGui.TableSetupColumn("A"u8);
                ImGui.TableSetupColumn("B"u8);
                ImGui.TableHeadersRow();
                ImGui.TableNextRow();
                ImGui.TableNextColumn();
                ImGui.Text("1"u8);
                ImGui.TableNextColumn();
                ImGui.Text("2"u8);
                ImGui.EndTable();
            }

            ImGui.Image(1, new Vec2(8, 8));
        }

        ImGui.End();
        ImGui.ShowDemoWindow(ref demo);
        ImGui.Render();
    }

    var draw = ImGui.GetDrawData();
    var scale = draw.FramebufferScale;
    var list = draw.CmdListCount > 0 ? draw.GetCmdList(0) : default;
    var cmd = list.CmdCount > 0 ? list.GetCmd(0) : default;
    Console.WriteLine(
        $"ImGui {ImGui.GetVersion()} valid={draw.Valid} vtx={draw.TotalVtxCount} idx={draw.TotalIdxCount} lists={draw.CmdListCount} scale={scale.X},{scale.Y} tex={draw.TextureCount} clip={cmd.ClipRect.Z} stride={ImDrawVert.Size}");
    if (!draw.Valid || draw.TotalVtxCount <= 0 || scale.X != 2f || list.VtxBuffer.Data == 0 || draw.TextureCount <= 0)
        return 1;
    if (io.Fonts.IsNull)
        return 1;
    if (DesktopNative.FreeTypeLoader() == 0)
        return 1;
    var plot = DesktopNative.PlotCreate();
    if (plot == 0)
        return 1;
    DesktopNative.PlotSetImGui(context);
    DesktopNative.PlotDestroy(plot);
    return 0;
}
finally
{
    ImGui.DestroyContext(context);
}

static partial class DesktopNative
{
    [LibraryImport("imgui", EntryPoint = "igFreeType_GetFontLoader")]
    internal static partial nint FreeTypeLoader();

    [LibraryImport("imgui", EntryPoint = "ipCreateContext")]
    internal static partial nint PlotCreate();

    [LibraryImport("imgui", EntryPoint = "ipDestroyContext")]
    internal static partial void PlotDestroy(nint context);

    [LibraryImport("imgui", EntryPoint = "ipSetImGuiContext")]
    internal static partial void PlotSetImGui(nint context);
}
