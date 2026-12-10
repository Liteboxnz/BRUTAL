using Brutal.GlfwApi;
using Brutal.Numerics;
using Brutal.ImGuiApi;

namespace Brutal.ImGuiApi.Backends;

/// <summary>
/// GLFW input for the shared ImGui C API. Events are queued on <see cref="ImGui.GetIO"/>,
/// the same calls a browser and a desktop host make.
/// </summary>
public sealed class ImGuiGlfwPlatform : IDisposable
{
    readonly GlfwWindow _window;
    double _time;

    public ImGuiGlfwPlatform(GlfwWindow window)
    {
        _window = window;
        window.OnMouseButton += OnMouseButton;
        window.OnScroll += OnScroll;
        window.OnKey += OnKey;
        window.OnChar += OnChar;
        window.OnFocus += OnFocus;
    }

    public void NewFrame()
    {
        var io = ImGui.GetIO();
        var size = _window.Size;
        var framebuffer = _window.FramebufferSize;
        io.DisplaySize = new Vec2(size.X, size.Y);
        if (size.X > 0 && size.Y > 0)
            io.DisplayFramebufferScale = new Vec2(framebuffer.X / (float)size.X, framebuffer.Y / (float)size.Y);

        var now = Glfw.Time;
        io.DeltaTime = _time > 0 ? (float)(now - _time) : 1f / 60f;
        _time = now;

        var cursor = _window.CursorPos;
        io.AddMousePosEvent((float)cursor.X, (float)cursor.Y);
    }

    public void Dispose()
    {
        _window.OnMouseButton -= OnMouseButton;
        _window.OnScroll -= OnScroll;
        _window.OnKey -= OnKey;
        _window.OnChar -= OnChar;
        _window.OnFocus -= OnFocus;
    }

    void OnMouseButton(GlfwWindow window, GlfwMouseButton button, GlfwButtonAction action, GlfwModifier mods)
    {
        if (window != _window)
            return;
        ImGui.GetIO().AddMouseButtonEvent((int)button, action == GlfwButtonAction.Press);
    }

    void OnScroll(GlfwWindow window, double2 offset)
    {
        if (window != _window)
            return;
        ImGui.GetIO().AddMouseWheelEvent((float)offset.X, (float)offset.Y);
    }

    void OnKey(GlfwWindow window, GlfwKey key, int scancode, GlfwKeyAction action, GlfwModifier mods)
    {
        if (window != _window || !TryMapKey(key, out var imguiKey))
            return;
        ImGui.GetIO().AddKeyEvent(imguiKey, action != GlfwKeyAction.Release);
    }

    void OnChar(GlfwWindow window, uint codepoint)
    {
        if (window != _window)
            return;
        ImGui.GetIO().AddInputCharacter(codepoint);
    }

    void OnFocus(GlfwWindow window, GlfwFocusEvent focusEvent)
    {
        if (window != _window)
            return;
        ImGui.GetIO().AddFocusEvent(focusEvent == GlfwFocusEvent.GainFocus);
    }

    static bool TryMapKey(GlfwKey key, out ImGuiKey imguiKey)
    {
        imguiKey = key switch
        {
            GlfwKey.Tab => ImGuiKey.Tab,
            GlfwKey.Left => ImGuiKey.LeftArrow,
            GlfwKey.Right => ImGuiKey.RightArrow,
            GlfwKey.Up => ImGuiKey.UpArrow,
            GlfwKey.Down => ImGuiKey.DownArrow,
            GlfwKey.PageUp => ImGuiKey.PageUp,
            GlfwKey.PageDown => ImGuiKey.PageDown,
            GlfwKey.Home => ImGuiKey.Home,
            GlfwKey.End => ImGuiKey.End,
            GlfwKey.Insert => ImGuiKey.Insert,
            GlfwKey.Delete => ImGuiKey.Delete,
            GlfwKey.Backspace => ImGuiKey.Backspace,
            GlfwKey.Space => ImGuiKey.Space,
            GlfwKey.Enter => ImGuiKey.Enter,
            GlfwKey.Escape => ImGuiKey.Escape,
            GlfwKey.LeftControl => ImGuiKey.LeftCtrl,
            GlfwKey.LeftShift => ImGuiKey.LeftShift,
            GlfwKey.LeftAlt => ImGuiKey.LeftAlt,
            GlfwKey.LeftSuper => ImGuiKey.LeftSuper,
            GlfwKey.RightControl => ImGuiKey.RightCtrl,
            GlfwKey.RightShift => ImGuiKey.RightShift,
            GlfwKey.RightAlt => ImGuiKey.RightAlt,
            GlfwKey.RightSuper => ImGuiKey.RightSuper,
            GlfwKey.Menu => ImGuiKey.Menu,
            GlfwKey.Number0 => ImGuiKey.Key0,
            GlfwKey.Number1 => ImGuiKey.Key1,
            GlfwKey.Number2 => ImGuiKey.Key2,
            GlfwKey.Number3 => ImGuiKey.Key3,
            GlfwKey.Number4 => ImGuiKey.Key4,
            GlfwKey.Number5 => ImGuiKey.Key5,
            GlfwKey.Number6 => ImGuiKey.Key6,
            GlfwKey.Number7 => ImGuiKey.Key7,
            GlfwKey.Number8 => ImGuiKey.Key8,
            GlfwKey.Number9 => ImGuiKey.Key9,
            GlfwKey.A => ImGuiKey.A,
            GlfwKey.B => ImGuiKey.B,
            GlfwKey.C => ImGuiKey.C,
            GlfwKey.D => ImGuiKey.D,
            GlfwKey.E => ImGuiKey.E,
            GlfwKey.F => ImGuiKey.F,
            GlfwKey.G => ImGuiKey.G,
            GlfwKey.H => ImGuiKey.H,
            GlfwKey.I => ImGuiKey.I,
            GlfwKey.J => ImGuiKey.J,
            GlfwKey.K => ImGuiKey.K,
            GlfwKey.L => ImGuiKey.L,
            GlfwKey.M => ImGuiKey.M,
            GlfwKey.N => ImGuiKey.N,
            GlfwKey.O => ImGuiKey.O,
            GlfwKey.P => ImGuiKey.P,
            GlfwKey.Q => ImGuiKey.Q,
            GlfwKey.R => ImGuiKey.R,
            GlfwKey.S => ImGuiKey.S,
            GlfwKey.T => ImGuiKey.T,
            GlfwKey.U => ImGuiKey.U,
            GlfwKey.V => ImGuiKey.V,
            GlfwKey.W => ImGuiKey.W,
            GlfwKey.X => ImGuiKey.X,
            GlfwKey.Y => ImGuiKey.Y,
            GlfwKey.Z => ImGuiKey.Z,
            GlfwKey.F1 => ImGuiKey.F1,
            GlfwKey.F2 => ImGuiKey.F2,
            GlfwKey.F3 => ImGuiKey.F3,
            GlfwKey.F4 => ImGuiKey.F4,
            GlfwKey.F5 => ImGuiKey.F5,
            GlfwKey.F6 => ImGuiKey.F6,
            GlfwKey.F7 => ImGuiKey.F7,
            GlfwKey.F8 => ImGuiKey.F8,
            GlfwKey.F9 => ImGuiKey.F9,
            GlfwKey.F10 => ImGuiKey.F10,
            GlfwKey.F11 => ImGuiKey.F11,
            GlfwKey.F12 => ImGuiKey.F12,
            GlfwKey.Apostrophe => ImGuiKey.Apostrophe,
            GlfwKey.Comma => ImGuiKey.Comma,
            GlfwKey.Minus => ImGuiKey.Minus,
            GlfwKey.Period => ImGuiKey.Period,
            GlfwKey.Slash => ImGuiKey.Slash,
            GlfwKey.Semicolon => ImGuiKey.Semicolon,
            GlfwKey.Equal => ImGuiKey.Equal,
            GlfwKey.LeftBracket => ImGuiKey.LeftBracket,
            GlfwKey.Backslash => ImGuiKey.Backslash,
            GlfwKey.RightBracket => ImGuiKey.RightBracket,
            GlfwKey.GraveAccent => ImGuiKey.GraveAccent,
            GlfwKey.CapsLock => ImGuiKey.CapsLock,
            GlfwKey.ScrollLock => ImGuiKey.ScrollLock,
            GlfwKey.NumLock => ImGuiKey.NumLock,
            GlfwKey.PrintScreen => ImGuiKey.PrintScreen,
            GlfwKey.Pause => ImGuiKey.Pause,
            GlfwKey.Kp0 => ImGuiKey.Keypad0,
            GlfwKey.Kp1 => ImGuiKey.Keypad1,
            GlfwKey.Kp2 => ImGuiKey.Keypad2,
            GlfwKey.Kp3 => ImGuiKey.Keypad3,
            GlfwKey.Kp4 => ImGuiKey.Keypad4,
            GlfwKey.Kp5 => ImGuiKey.Keypad5,
            GlfwKey.Kp6 => ImGuiKey.Keypad6,
            GlfwKey.Kp7 => ImGuiKey.Keypad7,
            GlfwKey.Kp8 => ImGuiKey.Keypad8,
            GlfwKey.Kp9 => ImGuiKey.Keypad9,
            GlfwKey.KpDecimal => ImGuiKey.KeypadDecimal,
            GlfwKey.KpDivide => ImGuiKey.KeypadDivide,
            GlfwKey.KpMultiply => ImGuiKey.KeypadMultiply,
            GlfwKey.KpSubtract => ImGuiKey.KeypadSubtract,
            GlfwKey.KpAdd => ImGuiKey.KeypadAdd,
            GlfwKey.KpEnter => ImGuiKey.KeypadEnter,
            GlfwKey.KpEqual => ImGuiKey.KeypadEqual,
            _ => ImGuiKey.None,
        };
        return imguiKey != ImGuiKey.None;
    }
}
