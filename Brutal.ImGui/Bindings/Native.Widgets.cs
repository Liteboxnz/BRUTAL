using System.Runtime.InteropServices;

namespace Brutal.ImGuiApi;

internal static partial class Native
{
    [LibraryImport(Lib, EntryPoint = "igStyleColorsDark")]
    internal static partial void StyleColorsDark();

    [LibraryImport(Lib, EntryPoint = "igStyle_SetFloat")]
    internal static partial void StyleSetFloat(int field, float value);

    [LibraryImport(Lib, EntryPoint = "igStyle_GetFloat")]
    internal static partial float StyleGetFloat(int field);

    [LibraryImport(Lib, EntryPoint = "igStyle_SetVec2")]
    internal static partial void StyleSetVec2(int field, float x, float y);

    [LibraryImport(Lib, EntryPoint = "igStyle_GetVec2")]
    internal static partial void StyleGetVec2(int field, out float x, out float y);

    [LibraryImport(Lib, EntryPoint = "igStyle_SetColor")]
    internal static partial void StyleSetColor(int index, float r, float g, float b, float a);

    [LibraryImport(Lib, EntryPoint = "igStyle_GetColor")]
    internal static partial void StyleGetColor(int index, out float r, out float g, out float b, out float a);

    [LibraryImport(Lib, EntryPoint = "igTextDisabled")]
    internal static partial void TextDisabled(nint text);

    [LibraryImport(Lib, EntryPoint = "igTextWrapped")]
    internal static partial void TextWrapped(nint text);

    [LibraryImport(Lib, EntryPoint = "igLabelText")]
    internal static partial void LabelText(nint label, nint text);

    [LibraryImport(Lib, EntryPoint = "igSeparator")]
    internal static partial void Separator();

    [LibraryImport(Lib, EntryPoint = "igSpacing")]
    internal static partial void Spacing();

    [LibraryImport(Lib, EntryPoint = "igDummy")]
    internal static partial void Dummy(float x, float y);

    [LibraryImport(Lib, EntryPoint = "igGetFrameHeight")]
    internal static partial float GetFrameHeight();

    [LibraryImport(Lib, EntryPoint = "igGetFrameHeightWithSpacing")]
    internal static partial float GetFrameHeightWithSpacing();

    [LibraryImport(Lib, EntryPoint = "igGetCursorPosX")]
    internal static partial float GetCursorPosX();

    [LibraryImport(Lib, EntryPoint = "igSetCursorPosX")]
    internal static partial void SetCursorPosX(float x);

    [LibraryImport(Lib, EntryPoint = "igGetWindowWidth")]
    internal static partial float GetWindowWidth();

    [LibraryImport(Lib, EntryPoint = "igCalcTextSize")]
    internal static partial void CalcTextSize(nint text, out float x, out float y);

    [LibraryImport(Lib, EntryPoint = "igSetWindowFocus")]
    internal static partial void SetWindowFocus(nint name);

    [LibraryImport(Lib, EntryPoint = "igSetItemTooltip")]
    internal static partial void SetItemTooltip(nint text);

    [LibraryImport(Lib, EntryPoint = "igSetNextWindowViewport")]
    internal static partial void SetNextWindowViewport(uint id);

    [LibraryImport(Lib, EntryPoint = "igIsItemHovered")]
    internal static partial int IsItemHovered(int flags);

    [LibraryImport(Lib, EntryPoint = "igIsItemClicked")]
    internal static partial int IsItemClicked(int button);

    [LibraryImport(Lib, EntryPoint = "igIsItemDeactivatedAfterEdit")]
    internal static partial int IsItemDeactivatedAfterEdit();

    [LibraryImport(Lib, EntryPoint = "igIsItemToggledOpen")]
    internal static partial int IsItemToggledOpen();

    [LibraryImport(Lib, EntryPoint = "igIsKeyDown")]
    internal static partial int IsKeyDown(int key);

    [LibraryImport(Lib, EntryPoint = "igIsMouseDoubleClicked")]
    internal static partial int IsMouseDoubleClicked(int button);

    [LibraryImport(Lib, EntryPoint = "igSetMouseCursor")]
    internal static partial void SetMouseCursor(int cursor);

    [LibraryImport(Lib, EntryPoint = "igBeginMenuBar")]
    internal static partial int BeginMenuBar();

    [LibraryImport(Lib, EntryPoint = "igEndMenuBar")]
    internal static partial void EndMenuBar();

    [LibraryImport(Lib, EntryPoint = "igBeginMenu")]
    internal static partial int BeginMenu(nint label, int enabled);

    [LibraryImport(Lib, EntryPoint = "igEndMenu")]
    internal static partial void EndMenu();

    [LibraryImport(Lib, EntryPoint = "igMenuItem")]
    internal static partial int MenuItem(nint label, nint shortcut, int selected, int enabled);

    [LibraryImport(Lib, EntryPoint = "igBeginDisabled")]
    internal static partial void BeginDisabled(int disabled);

    [LibraryImport(Lib, EntryPoint = "igEndDisabled")]
    internal static partial void EndDisabled();

    [LibraryImport(Lib, EntryPoint = "igOpenPopup")]
    internal static partial void OpenPopup(nint id, int flags);

    [LibraryImport(Lib, EntryPoint = "igBeginPopup")]
    internal static partial int BeginPopup(nint id, int flags);

    [LibraryImport(Lib, EntryPoint = "igBeginPopupContextItem")]
    internal static partial int BeginPopupContextItem(nint id, int flags);

    [LibraryImport(Lib, EntryPoint = "igEndPopup")]
    internal static partial void EndPopup();

    [LibraryImport(Lib, EntryPoint = "igCheckbox")]
    internal static partial int Checkbox(nint label, ref byte value);

    [LibraryImport(Lib, EntryPoint = "igSelectable")]
    internal static partial int Selectable(nint label, int selected, int flags, float width, float height);

    [LibraryImport(Lib, EntryPoint = "igDragFloat")]
    internal static partial int DragFloat(nint label, ref float value, float speed, float min, float max, nint format);

    [LibraryImport(Lib, EntryPoint = "igDragFloatN")]
    internal static partial int DragFloatN(nint label, nint value, int components, float speed, float min, float max, nint format);

    [LibraryImport(Lib, EntryPoint = "igDragInt")]
    internal static partial int DragInt(nint label, ref int value, float speed, int min, int max);

    [LibraryImport(Lib, EntryPoint = "igColorEdit3")]
    internal static partial int ColorEdit3(nint label, nint color);

    [LibraryImport(Lib, EntryPoint = "igColorEdit4")]
    internal static partial int ColorEdit4(nint label, nint color);

    [LibraryImport(Lib, EntryPoint = "igCombo")]
    internal static partial int Combo(nint label, ref int current, nint items);

    [LibraryImport(Lib, EntryPoint = "igBeginCombo")]
    internal static partial int BeginCombo(nint label, nint preview, int flags);

    [LibraryImport(Lib, EntryPoint = "igEndCombo")]
    internal static partial void EndCombo();

    [LibraryImport(Lib, EntryPoint = "igInputTextMultiline")]
    internal static partial int InputTextMultiline(nint label, nint buffer, int bufferSize, float width, float height);

    [LibraryImport(Lib, EntryPoint = "igInvisibleButton")]
    internal static partial int InvisibleButton(nint id, float width, float height);

    [LibraryImport(Lib, EntryPoint = "igPushFont")]
    internal static partial void PushFont(nint font, float size);

    [LibraryImport(Lib, EntryPoint = "igPopFont")]
    internal static partial void PopFont();

    [LibraryImport(Lib, EntryPoint = "igGetFont")]
    internal static partial nint GetFont();

    [LibraryImport(Lib, EntryPoint = "igGetFontSize")]
    internal static partial float GetFontSize();

    [LibraryImport(Lib, EntryPoint = "igPushItemWidth")]
    internal static partial void PushItemWidth(float width);

    [LibraryImport(Lib, EntryPoint = "igPopItemWidth")]
    internal static partial void PopItemWidth();

    [LibraryImport(Lib, EntryPoint = "igPushTextWrapPos")]
    internal static partial void PushTextWrapPos(float x);

    [LibraryImport(Lib, EntryPoint = "igPopTextWrapPos")]
    internal static partial void PopTextWrapPos();

    [LibraryImport(Lib, EntryPoint = "igSetItemDefaultFocus")]
    internal static partial void SetItemDefaultFocus();

    [LibraryImport(Lib, EntryPoint = "igSetNextItemOpen")]
    internal static partial void SetNextItemOpen(int isOpen, int cond);

    [LibraryImport(Lib, EntryPoint = "igGetColorU32Col")]
    internal static partial uint GetColorU32Col(int index, float alphaMul);

    [LibraryImport(Lib, EntryPoint = "igGetColorU32Vec4")]
    internal static partial uint GetColorU32Vec4(float r, float g, float b, float a);

    [LibraryImport(Lib, EntryPoint = "igImageTexture")]
    internal static partial void ImageTexture(ulong texId, float width, float height, float uv0X, float uv0Y, float uv1X, float uv1Y);

    [LibraryImport(Lib, EntryPoint = "igImageWithBg")]
    internal static partial void ImageWithBg(ulong texId, float width, float height, float uv0X, float uv0Y, float uv1X, float uv1Y, float bgR, float bgG, float bgB, float bgA, float tintR, float tintG, float tintB, float tintA);

    [LibraryImport(Lib, EntryPoint = "igTableSetupScrollFreeze")]
    internal static partial void TableSetupScrollFreeze(int cols, int rows);

    [LibraryImport(Lib, EntryPoint = "igBeginDragDropSource")]
    internal static partial int BeginDragDropSource(int flags);

    [LibraryImport(Lib, EntryPoint = "igSetDragDropPayload")]
    internal static partial int SetDragDropPayload(nint type, nint data, int size);

    [LibraryImport(Lib, EntryPoint = "igEndDragDropSource")]
    internal static partial void EndDragDropSource();

    [LibraryImport(Lib, EntryPoint = "igBeginDragDropTarget")]
    internal static partial int BeginDragDropTarget();

    [LibraryImport(Lib, EntryPoint = "igAcceptDragDropPayload")]
    internal static partial nint AcceptDragDropPayload(nint type, int flags);

    [LibraryImport(Lib, EntryPoint = "igGetDragDropPayload")]
    internal static partial nint GetDragDropPayload();

    [LibraryImport(Lib, EntryPoint = "igEndDragDropTarget")]
    internal static partial void EndDragDropTarget();

    [LibraryImport(Lib, EntryPoint = "igPayload_IsDataType")]
    internal static partial int PayloadIsDataType(nint payload, nint type);

    [LibraryImport(Lib, EntryPoint = "igPayload_IsDelivery")]
    internal static partial int PayloadIsDelivery(nint payload);

    [LibraryImport(Lib, EntryPoint = "igPayload_GetDataSize")]
    internal static partial int PayloadGetDataSize(nint payload);

    [LibraryImport(Lib, EntryPoint = "igPayload_GetData")]
    internal static partial nint PayloadGetData(nint payload);

    [LibraryImport(Lib, EntryPoint = "igFont_GetDebugName")]
    internal static partial nint FontGetDebugName(nint font);

    [LibraryImport(Lib, EntryPoint = "igIo_GetKeyAlt")]
    internal static partial int IoGetKeyAlt(nint io);

    [LibraryImport(Lib, EntryPoint = "igIo_GetKeyShift")]
    internal static partial int IoGetKeyShift(nint io);

    [LibraryImport(Lib, EntryPoint = "igIo_GetWantTextInput")]
    internal static partial int IoGetWantTextInput(nint io);

    [LibraryImport(Lib, EntryPoint = "igDrawList_AddRectFilledMultiColor")]
    internal static partial void DrawListAddRectFilledMultiColor(nint drawList, float x1, float y1, float x2, float y2, uint upperLeft, uint upperRight, uint lowerRight, uint lowerLeft);

    [LibraryImport(Lib, EntryPoint = "igDrawList_AddImageQuad")]
    internal static partial void DrawListAddImageQuad(nint drawList, ulong texId, nint pos, nint uv, uint color);

    [LibraryImport(Lib, EntryPoint = "igDrawList_AddTextFont")]
    internal static partial void DrawListAddTextFont(nint drawList, nint font, float fontSize, float x, float y, uint color, nint text, float wrapWidth, nint clip);
}
