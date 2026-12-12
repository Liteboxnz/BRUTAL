using System.Text;
using Brutal.Numerics;

namespace Brutal.ImGuiApi;

/// <summary>
/// View of the current context's <c>ImGuiIO</c>. Fields are read and written by the C API,
/// so desktop and browser-wasm share this type even though the native struct layout does not.
/// </summary>
public readonly struct ImGuiIO
{
    private readonly nint _handle;

    internal ImGuiIO(nint handle) => _handle = handle;

    public bool IsNull => _handle == 0;

    public ImGuiConfigFlags ConfigFlags
    {
        get => (ImGuiConfigFlags)Native.IoGetConfigFlags(_handle);
        set => Native.IoSetConfigFlags(_handle, (int)value);
    }

    public ImGuiBackendFlags BackendFlags
    {
        get => (ImGuiBackendFlags)Native.IoGetBackendFlags(_handle);
        set => Native.IoSetBackendFlags(_handle, (int)value);
    }

    public Vec2 DisplaySize
    {
        get
        {
            Native.IoGetDisplaySize(_handle, out var x, out var y);
            return new Vec2(x, y);
        }
        set => Native.IoSetDisplaySize(_handle, value.X, value.Y);
    }

    /// <summary>
    /// Pixels per display unit. A HiDPI window whose framebuffer is twice the window size uses (2, 2).
    /// Mouse positions stay in window coordinates. The scale is copied into <see cref="ImDrawData.FramebufferScale"/>.
    /// </summary>
    public Vec2 DisplayFramebufferScale
    {
        get
        {
            Native.IoGetDisplayFramebufferScale(_handle, out var x, out var y);
            return new Vec2(x, y);
        }
        set => Native.IoSetDisplayFramebufferScale(_handle, value.X, value.Y);
    }

    public float DeltaTime
    {
        get => Native.IoGetDeltaTime(_handle);
        set => Native.IoSetDeltaTime(_handle, value);
    }

    public float Framerate => DeltaTime > 0f ? 1f / DeltaTime : 0f;

    public float2 MousePos
    {
        get
        {
            Native.IoGetMousePos(_handle, out var x, out var y);
            return new float2(x, y);
        }
    }

    public bool WantCaptureMouse => Native.IoGetWantCaptureMouse(_handle) != 0;

    public bool WantCaptureKeyboard => Native.IoGetWantCaptureKeyboard(_handle) != 0;

    /// <summary>
    /// Path of the ini file. Null disables it. The native library copies the bytes,
    /// so the managed string does not have to stay alive.
    /// </summary>
    public string? IniFilename
    {
        get
        {
            var pointer = Native.IoGetIniFilename(_handle);
            return pointer == 0 ? null : ImGui.FromUtf8(pointer);
        }
        set
        {
            if (value is null)
            {
                Native.IoSetIniFilename(_handle, 0);
                return;
            }

            var bytes = Encoding.UTF8.GetBytes(value + "\0");
            unsafe
            {
                fixed (byte* buffer = bytes)
                    Native.IoSetIniFilename(_handle, (nint)buffer);
            }
        }
    }

    public void AddMousePosEvent(float x, float y) => Native.IoAddMousePosEvent(_handle, x, y);

    public void AddMouseButtonEvent(int button, bool down) => Native.IoAddMouseButtonEvent(_handle, button, down ? 1 : 0);

    public void AddMouseWheelEvent(float wheelX, float wheelY) => Native.IoAddMouseWheelEvent(_handle, wheelX, wheelY);

    public void AddKeyEvent(int key, bool down) => Native.IoAddKeyEvent(_handle, key, down ? 1 : 0);

    public void AddInputCharacter(uint c) => Native.IoAddInputCharacter(_handle, c);

    public void AddFocusEvent(bool focused) => Native.IoAddFocusEvent(_handle, focused ? 1 : 0);

    public void AddMouseViewportEvent(uint viewportId) => Native.IoAddMouseViewportEvent(_handle, viewportId);

    public float MouseWheel => Native.IoGetMouseWheel(_handle);

    public bool IsMouseDown(int button) => Native.IoGetMouseDown(_handle, button) != 0;

    public bool KeyCtrl => Native.IoGetKeyCtrl(_handle) != 0;

    public bool KeyAlt => Native.IoGetKeyAlt(_handle) != 0;

    public bool KeyShift => Native.IoGetKeyShift(_handle) != 0;

    public bool WantTextInput => Native.IoGetWantTextInput(_handle) != 0;

    public float MouseDragMaxDistanceSqr(int button) => Native.IoGetMouseDragMaxDistanceSqr(_handle, button);

    public Vec2 MouseDelta
    {
        get
        {
            Native.IoGetMouseDelta(_handle, out var x, out var y);
            return new Vec2(x, y);
        }
    }

    public nint BackendRendererUserData
    {
        get => Native.IoGetBackendRendererUserData(_handle);
        set => Native.IoSetBackendRendererUserData(_handle, value);
    }

    public nint BackendPlatformUserData
    {
        get => Native.IoGetBackendPlatformUserData(_handle);
        set => Native.IoSetBackendPlatformUserData(_handle, value);
    }

    public string? BackendRendererName
    {
        set => SetOwnedName(value, Native.IoSetBackendRendererName);
    }

    public string? BackendPlatformName
    {
        set => SetOwnedName(value, Native.IoSetBackendPlatformName);
    }

    private unsafe void SetOwnedName(string? value, Action<nint, nint> setter)
    {
        if (value is null)
        {
            setter(_handle, 0);
            return;
        }

        var bytes = Encoding.UTF8.GetBytes(value + "\0");
        fixed (byte* buffer = bytes)
            setter(_handle, (nint)buffer);
    }

    public void AddKeyEvent(ImGuiKey key, bool down) => AddKeyEvent((int)key, down);

    public ImFontAtlas Fonts => new(Native.IoGetFonts(_handle));
}
