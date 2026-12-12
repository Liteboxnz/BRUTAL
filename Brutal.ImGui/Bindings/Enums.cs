namespace Brutal.ImGuiApi;

[Flags]
public enum ImGuiConfigFlags
{
    None = 0,
    NavEnableKeyboard = 1 << 0,
    NavEnableGamepad = 1 << 1,
    NoMouse = 1 << 4,
    NoMouseCursorChange = 1 << 5,
    NoKeyboard = 1 << 6,
    DockingEnable = 1 << 7,
    ViewportsEnable = 1 << 10,
}

[Flags]
public enum ImGuiBackendFlags
{
    None = 0,
    HasGamepad = 1 << 0,
    HasMouseCursors = 1 << 1,
    HasSetMousePos = 1 << 2,
    RendererHasVtxOffset = 1 << 3,
    RendererHasTextures = 1 << 4,
    RendererHasViewports = 1 << 10,
    PlatformHasViewports = 1 << 11,
    HasMouseHoveredViewport = 1 << 12,
}

[Flags]
public enum ImGuiWindowFlags
{
    None = 0,
    NoTitleBar = 1 << 0,
    NoResize = 1 << 1,
    NoMove = 1 << 2,
    NoScrollbar = 1 << 3,
    NoScrollWithMouse = 1 << 4,
    NoCollapse = 1 << 5,
    AlwaysAutoResize = 1 << 6,
    NoBackground = 1 << 7,
    NoSavedSettings = 1 << 8,
    NoMouseInputs = 1 << 9,
    MenuBar = 1 << 10,
    NoFocusOnAppearing = 1 << 12,
    NoBringToFrontOnFocus = 1 << 13,
    NoDocking = 1 << 19,
    NoNavInputs = 1 << 16,
    NoNavFocus = 1 << 17,
    NoInputs = NoMouseInputs | NoNavInputs | NoNavFocus,
}

/// <summary>
/// Passed whole to <c>SetNextWindowSize</c>. Dear ImGui does not treat this as a bitfield.
/// </summary>
public enum ImGuiCond
{
    None = 0,
    Always = 1 << 0,
    Once = 1 << 1,
    FirstUseEver = 1 << 2,
    Appearing = 1 << 3,
}

[Flags]
public enum ImGuiInputTextFlags
{
    None = 0,
    CharsDecimal = 1 << 0,
    CharsHexadecimal = 1 << 1,
    CharsScientific = 1 << 2,
    CharsUppercase = 1 << 3,
    CharsNoBlank = 1 << 4,
    AllowTabInput = 1 << 5,
    EnterReturnsTrue = 1 << 6,
    EscapeClearsAll = 1 << 7,
    CtrlEnterForNewLine = 1 << 8,
    ReadOnly = 1 << 9,
    Password = 1 << 10,
    AlwaysOverwrite = 1 << 11,
    AutoSelectAll = 1 << 12,
    NoHorizontalScroll = 1 << 15,
    WordWrap = 1 << 24,
}

[Flags]
public enum ImGuiTreeNodeFlags
{
    None = 0,
    Selected = 1 << 0,
    Framed = 1 << 1,
    NoTreePushOnOpen = 1 << 3,
    DefaultOpen = 1 << 5,
    OpenOnDoubleClick = 1 << 6,
    OpenOnArrow = 1 << 7,
    Leaf = 1 << 8,
    Bullet = 1 << 9,
    AllowOverlap = 1 << 2,
    SpanAvailWidth = 1 << 11,
    DrawLinesToNodes = 1 << 20,
    CollapsingHeader = Framed | NoTreePushOnOpen,
}

[Flags]
public enum ImGuiTableFlags
{
    None = 0,
    Resizable = 1 << 0,
    Reorderable = 1 << 1,
    Hideable = 1 << 2,
    Sortable = 1 << 3,
    NoSavedSettings = 1 << 4,
    RowBg = 1 << 6,
    BordersInnerH = 1 << 7,
    BordersOuterH = 1 << 8,
    BordersInnerV = 1 << 9,
    BordersOuterV = 1 << 10,
    BordersH = BordersInnerH | BordersOuterH,
    BordersV = BordersInnerV | BordersOuterV,
    BordersInner = BordersInnerV | BordersInnerH,
    BordersOuter = BordersOuterV | BordersOuterH,
    Borders = BordersInner | BordersOuter,
    SizingFixedFit = 1 << 13,
    SizingFixedSame = 2 << 13,
    SizingStretchProp = 3 << 13,
    SizingStretchSame = 4 << 13,
    ScrollX = 1 << 24,
    ScrollY = 1 << 25,
}

[Flags]
public enum ImGuiTableColumnFlags
{
    None = 0,
    WidthStretch = 1 << 3,
    WidthFixed = 1 << 4,
    NoResize = 1 << 5,
    NoSort = 1 << 9,
}

public enum ImGuiTextureStatus
{
    Ok = 0,
    Destroyed = 1,
    WantCreate = 2,
    WantUpdates = 3,
    WantDestroy = 4,
}

public enum ImGuiTextureFormat
{
    Rgba32 = 0,
    Alpha8 = 1,
}

/// <summary>
/// Named keys start at 512 and follow Dear ImGui 1.93's <c>ImGuiKey</c> order.
/// Modifier chords are <see cref="ImGuiMod"/>.
/// </summary>
public enum ImGuiKey
{
    None = 0,
    Tab = 512,
    LeftArrow,
    RightArrow,
    UpArrow,
    DownArrow,
    PageUp,
    PageDown,
    Home,
    End,
    Insert,
    Delete,
    Backspace,
    Space,
    Enter,
    Escape,
    LeftCtrl,
    LeftShift,
    LeftAlt,
    LeftSuper,
    RightCtrl,
    RightShift,
    RightAlt,
    RightSuper,
    Menu,
    Key0,
    Key1,
    Key2,
    Key3,
    Key4,
    Key5,
    Key6,
    Key7,
    Key8,
    Key9,
    A,
    B,
    C,
    D,
    E,
    F,
    G,
    H,
    I,
    J,
    K,
    L,
    M,
    N,
    O,
    P,
    Q,
    R,
    S,
    T,
    U,
    V,
    W,
    X,
    Y,
    Z,
    F1,
    F2,
    F3,
    F4,
    F5,
    F6,
    F7,
    F8,
    F9,
    F10,
    F11,
    F12,
    F13,
    F14,
    F15,
    F16,
    F17,
    F18,
    F19,
    F20,
    F21,
    F22,
    F23,
    F24,
    Apostrophe,
    Comma,
    Minus,
    Period,
    Slash,
    Semicolon,
    Equal,
    LeftBracket,
    Backslash,
    RightBracket,
    GraveAccent,
    CapsLock,
    ScrollLock,
    NumLock,
    PrintScreen,
    Pause,
    Keypad0,
    Keypad1,
    Keypad2,
    Keypad3,
    Keypad4,
    Keypad5,
    Keypad6,
    Keypad7,
    Keypad8,
    Keypad9,
    KeypadDecimal,
    KeypadDivide,
    KeypadMultiply,
    KeypadSubtract,
    KeypadAdd,
    KeypadEnter,
    KeypadEqual,
    AppBack,
    AppForward,
    Oem102,
}

public enum ImGuiDir
{
    None = -1,
    Left = 0,
    Right = 1,
    Up = 2,
    Down = 3,
}

[Flags]
public enum ImGuiDockNodeFlags
{
    None = 0,
    DockSpace = 1 << 10,
}

public enum ImGuiDockNodeFlagsPrivate
{
    None = 0,
    DockSpace = 1 << 10,
}

[Flags]
public enum ImGuiViewportFlags
{
    None = 0,
    NoRendererClear = 1 << 8,
}

[Flags]
public enum ImDrawFlags
{
    None = 0,
    Closed = 1 << 9,
    RoundCornersTop = 1 << 4 | 1 << 5,
    RoundCornersAll = 1 << 4 | 1 << 5 | 1 << 6 | 1 << 7,
}

public enum ImGuiCol
{
    Text = 0,
    TextDisabled = 1,
    WindowBg = 2,
    ChildBg = 3,
    PopupBg = 4,
    Border = 5,
    FrameBg = 7,
    TitleBg = 10,
    TitleBgActive = 11,
    MenuBarBg = 13,
    Button = 22,
    ButtonHovered = 23,
    ButtonActive = 24,
    Header = 25,
    HeaderHovered = 26,
    HeaderActive = 27,
    Separator = 28,
    TabHovered = 35,
    Tab = 36,
    TabSelected = 37,
    DockingEmptyBg = 43,
    DragDropTarget = 56,
}

public enum ImGuiStyleVar
{
    WindowPadding = 2,
    WindowRounding = 3,
    WindowBorderSize = 4,
    FramePadding = 11,
    ItemSpacing = 14,
}

public enum ImGuiMouseButton
{
    Left = 0,
    Right = 1,
    Middle = 2,
}

[Flags]
public enum ImGuiChildFlags
{
    None = 0,
    Borders = 1 << 0,
}

[Flags]
public enum ImGuiHoveredFlags
{
    None = 0,
}

[Flags]
public enum ImGuiFocusedFlags
{
    None = 0,
    ChildWindows = 1 << 0,
    RootWindow = 1 << 1,
    RootAndChildWindows = ChildWindows | RootWindow,
}

[Flags]
public enum ImGuiSelectableFlags
{
    None = 0,
    SpanAllColumns = 1 << 1,
}

[Flags]
public enum ImGuiDragDropFlags
{
    None = 0,
    AcceptBeforeDelivery = 1 << 10,
    AcceptNoDrawDefaultRect = 1 << 11,
}

public enum ImGuiMouseCursor
{
    None = -1,
    Arrow = 0,
    TextInput = 1,
    Hand = 7,
}

public static class ImGuiMod
{
    public const int Ctrl = 1 << 12;
    public const int Shift = 1 << 13;
    public const int Alt = 1 << 14;
    public const int Super = 1 << 15;
}
