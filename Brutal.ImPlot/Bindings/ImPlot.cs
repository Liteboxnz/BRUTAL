using System.Runtime.InteropServices;
using Brutal.ImGuiApi;

namespace Brutal.ImPlotApi;

public enum ImAxis
{
    X1 = 0,
    X2 = 1,
    X3 = 2,
    Y1 = 3,
    Y2 = 4,
    Y3 = 5,
}

public enum ImPlotCond
{
    None = 0,
    Always = 1,
    Once = 2,
}

[Flags]
public enum ImPlotAxisFlags
{
    None = 0,
    NoLabel = 1 << 0,
    NoGridLines = 1 << 1,
    NoTickMarks = 1 << 2,
    NoTickLabels = 1 << 3,
    AutoFit = 1 << 11,
}

[Flags]
public enum ImPlotLineFlags
{
    None = 0,
}

[Flags]
public enum ImPlotFlags
{
    None = 0,
}

/// <summary>
/// ImPlot compiled into the desktop <c>imgui</c> library. browser-wasm does not export these symbols.
/// </summary>
public static partial class ImPlot
{
    private const string Lib = "imgui";

    [LibraryImport(Lib, EntryPoint = "ipCreateContext")]
    private static partial nint CreateContextNative();

    [LibraryImport(Lib, EntryPoint = "ipDestroyContext")]
    private static partial void DestroyContextNative(nint context);

    [LibraryImport(Lib, EntryPoint = "ipSetImGuiContext")]
    private static partial void SetImGuiContextNative(nint context);

    [LibraryImport(Lib, EntryPoint = "ipBeginPlot")]
    private static partial byte BeginPlotNative(nint title, float width, float height, int flags);

    [LibraryImport(Lib, EntryPoint = "ipEndPlot")]
    private static partial void EndPlotNative();

    [LibraryImport(Lib, EntryPoint = "ipSetupAxis")]
    private static partial void SetupAxisNative(int axis, nint label, int flags);

    [LibraryImport(Lib, EntryPoint = "ipSetupAxisLimits")]
    private static partial void SetupAxisLimitsNative(int axis, double min, double max, int cond);

    [LibraryImport(Lib, EntryPoint = "ipPlotLine")]
    private static partial void PlotLineNative(nint label, nint values, int count, double xScale, double xStart, int flags, int offset);

    public static nint CreateContext() => CreateContextNative();

    public static void DestroyContext(nint context = 0) => DestroyContextNative(context);

    public static void SetImGuiContext(nint context) => SetImGuiContextNative(context);

    public static unsafe bool BeginPlot(ReadOnlySpan<byte> title, Vec2 size, ImPlotFlags flags = ImPlotFlags.None)
    {
        var buffer = stackalloc byte[title.Length + 1];
        Terminate(title, buffer);
        return BeginPlotNative((nint)buffer, size.X, size.Y, (int)flags) != 0;
    }

    public static void EndPlot() => EndPlotNative();

    public static unsafe void SetupAxis(ImAxis axis, ReadOnlySpan<byte> label, ImPlotAxisFlags flags = ImPlotAxisFlags.None)
    {
        var buffer = stackalloc byte[label.Length + 1];
        Terminate(label, buffer);
        SetupAxisNative((int)axis, (nint)buffer, (int)flags);
    }

    public static void SetupAxisLimits(ImAxis axis, double min, double max, ImPlotCond condition = ImPlotCond.Once) =>
        SetupAxisLimitsNative((int)axis, min, max, (int)condition);

    private static unsafe void Terminate(ReadOnlySpan<byte> text, byte* buffer)
    {
        for (var i = 0; i < text.Length; i++)
            buffer[i] = text[i];
        buffer[text.Length] = 0;
    }

    public static unsafe void PlotLine(ReadOnlySpan<byte> label, ReadOnlySpan<float> values, double xScale = 1, double xStart = 0, ImPlotLineFlags flags = ImPlotLineFlags.None, int offset = 0)
    {
        var buffer = stackalloc byte[label.Length + 1];
        Terminate(label, buffer);
        fixed (float* data = values)
            PlotLineNative((nint)buffer, (nint)data, values.Length, xScale, xStart, (int)flags, offset);
    }
}
