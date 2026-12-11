//-----------------------------------------------------------------------------
// Shared Dear ImGui configuration for every ImBindings static library.
//
// Compiled in with -DIMGUI_USER_CONFIG="imconfig_bindings.h" on win-x64,
// linux-x64, osx-x64, osx-arm64, and browser-wasm. Keep this header free of
// platform #ifdefs. A define that changes a struct on only one target splits
// the C# binding.
//
// Do not enable any of the following without regenerating that binding.
// Each one changes public struct layout:
//   IMGUI_DISABLE_OBSOLETE_FUNCTIONS
//     drops ImGuiStyle trailing fields (AntiAliasedLinesUseTex, CurveTessellationTol)
//   IMGUI_USE_WCHAR32
//     ImWchar becomes 32-bit and every glyph index grows
//   #define ImDrawIdx unsigned int
//     index buffer element grows from 2 to 4 bytes
//   #define ImTextureID <something other than ImU64>
//     ImTextureRef and ImDrawCmd change size
//
// ImTextureID is already ImU64 in this Dear ImGui (1.91.4+). Leave it alone:
// a 64-bit integer is the same width on wasm32 and on 64-bit desktop, which
// a pointer is not.
//-----------------------------------------------------------------------------

#pragma once
