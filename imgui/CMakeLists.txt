cmake_minimum_required(VERSION 3.20)

# Static Dear ImGui for win-x64, linux-x64, osx-x64, osx-arm64, and browser-wasm.
#
# Desktop (from this tree, after the imgui submodule is checked out):
#   cmake -S . -B build -DCMAKE_BUILD_TYPE=Release
#   cmake --build build --config Release
#   cmake --install build --config Release --prefix dist
#
# wasm32 (emsdk on PATH):
#   emcmake cmake -S . -B build-wasm -DCMAKE_BUILD_TYPE=Release -DIMBIND_RID=browser-wasm
#   cmake --build build-wasm --config Release
#   cmake --install build-wasm --config Release --prefix dist
#
# Install layout matches a NuGet package that flows through buildTransitive:
#   buildTransitive/LiteboxNZ.Brutal.ImGui.targets
#   include/                         public headers + imconfig_bindings.h
#   native/<rid>/                    static archive, plus a shared library for JIT
#   layout/<rid>.json                sizeof/offsetof report from the probe
#
# The static archive is the NativeAOT and browser-wasm link input. On Windows
# it is built with the static CRT (/MT). NativeAOT's link line retargets the
# Universal CRT to ucrt.dll; /MD would embed MSVCRT and warn LNK4098.
# The shared library (imgui.dll, libimgui.so, libimgui.dylib) uses the dynamic
# CRT so a JIT `dotnet run` can load it. browser-wasm stays static.
#
# IMBIND_RID defaults from the host. Set it explicitly in CI.

project(BrutalImGui LANGUAGES CXX)

set(CMAKE_CXX_STANDARD 11)
set(CMAKE_CXX_STANDARD_REQUIRED ON)
set(CMAKE_CXX_EXTENSIONS OFF)
set(CMAKE_POSITION_INDEPENDENT_CODE ON)

set(IMGUI_DIR "${CMAKE_CURRENT_SOURCE_DIR}/external/imgui" CACHE PATH "Path to the Dear ImGui checkout")
if(NOT EXISTS "${IMGUI_DIR}/imgui.h")
    message(FATAL_ERROR "Dear ImGui headers not found at ${IMGUI_DIR}. The vendored docking sources belong in external/imgui (see IMGUI_PIN.txt).")
endif()

set(IMBIND_RID "" CACHE STRING "NuGet/runtime identifier: win-x64, linux-x64, osx-x64, osx-arm64, browser-wasm")
if(NOT IMBIND_RID)
    if(EMSCRIPTEN)
        set(IMBIND_RID "browser-wasm")
    elseif(WIN32)
        set(IMBIND_RID "win-x64")
    elseif(APPLE)
        if(CMAKE_OSX_ARCHITECTURES MATCHES "x86_64" OR CMAKE_SYSTEM_PROCESSOR MATCHES "^(x86_64|amd64|AMD64)$")
            set(IMBIND_RID "osx-x64")
        else()
            set(IMBIND_RID "osx-arm64")
        endif()
    else()
        set(IMBIND_RID "linux-x64")
    endif()
endif()

option(IMBIND_BUILD_PROBE "Build the layout probe and install layout/<rid>.json" ON)
option(IMBIND_BUILD_SHARED "Also build a shared library a JIT host can P/Invoke" ON)

set(IMBIND_IMGUI_GIT "")
if(EXISTS "${IMGUI_DIR}/IMGUI_PIN.txt")
    file(READ "${IMGUI_DIR}/IMGUI_PIN.txt" IMBIND_PIN_TEXT)
    string(REGEX MATCH "commit: ([0-9a-fA-F]+)" IMBIND_PIN_MATCH "${IMBIND_PIN_TEXT}")
    if(CMAKE_MATCH_1)
        set(IMBIND_IMGUI_GIT "${CMAKE_MATCH_1}")
    endif()
endif()
if(NOT IMBIND_IMGUI_GIT)
    execute_process(
        COMMAND git -C "${IMGUI_DIR}" rev-parse --show-toplevel
        OUTPUT_VARIABLE IMBIND_GIT_TOP
        OUTPUT_STRIP_TRAILING_WHITESPACE
        RESULT_VARIABLE IMBIND_GIT_TOP_RESULT
        ERROR_QUIET
    )
    # A vendored tree with no .git of its own must not inherit the parent repository hash.
    file(TO_CMAKE_PATH "${IMBIND_GIT_TOP}" IMBIND_GIT_TOP)
    file(TO_CMAKE_PATH "${IMGUI_DIR}" IMBIND_IMGUI_DIR_NORM)
    if(IMBIND_GIT_TOP_RESULT EQUAL 0 AND IMBIND_GIT_TOP STREQUAL IMBIND_IMGUI_DIR_NORM)
        execute_process(
            COMMAND git -C "${IMGUI_DIR}" rev-parse HEAD
            OUTPUT_VARIABLE IMBIND_IMGUI_GIT
            OUTPUT_STRIP_TRAILING_WHITESPACE
            RESULT_VARIABLE IMBIND_GIT_RESULT
            ERROR_QUIET
        )
        if(NOT IMBIND_GIT_RESULT EQUAL 0)
            set(IMBIND_IMGUI_GIT "")
        endif()
    endif()
endif()

set(IMBIND_SOURCES
    "${IMGUI_DIR}/imgui.cpp"
    "${IMGUI_DIR}/imgui_draw.cpp"
    "${IMGUI_DIR}/imgui_tables.cpp"
    "${IMGUI_DIR}/imgui_widgets.cpp"
    "${IMGUI_DIR}/imgui_demo.cpp"
    "${CMAKE_CURRENT_SOURCE_DIR}/src/imbindings_api.cpp"
    "${CMAKE_CURRENT_SOURCE_DIR}/src/imbindings_extra.cpp"
)

# Desktop builds FreeType and ImPlot into this same library. browser-wasm keeps
# the core sources above and draws with the WebGPU backend.
set(IMBIND_FREETYPE_TAG "VER-2-13-3")
set(IMBIND_IMPLOT_TAG "v0.17")
if(NOT EMSCRIPTEN)
    include(FetchContent)
    if(POLICY CMP0169)
        cmake_policy(SET CMP0169 OLD)
    endif()
    # One CRT in both the static archive (NativeAOT) and the shared library.
    # FreeType is linked into both, so they cannot mix /MT and /MD.
    if(MSVC)
        set(CMAKE_MSVC_RUNTIME_LIBRARY "MultiThreaded$<$<CONFIG:Debug>:Debug>")
    endif()
    set(FT_DISABLE_ZLIB ON CACHE BOOL "" FORCE)
    set(FT_DISABLE_BZIP2 ON CACHE BOOL "" FORCE)
    set(FT_DISABLE_PNG ON CACHE BOOL "" FORCE)
    set(FT_DISABLE_HARFBUZZ ON CACHE BOOL "" FORCE)
    set(FT_DISABLE_BROTLI ON CACHE BOOL "" FORCE)
    set(SKIP_INSTALL_ALL ON CACHE BOOL "" FORCE)
    FetchContent_Declare(freetype
        GIT_REPOSITORY https://github.com/freetype/freetype.git
        GIT_TAG ${IMBIND_FREETYPE_TAG}
        GIT_SHALLOW TRUE
    )
    FetchContent_MakeAvailable(freetype)
    if(MSVC)
        set_property(TARGET freetype PROPERTY MSVC_RUNTIME_LIBRARY "MultiThreaded$<$<CONFIG:Debug>:Debug>")
    endif()

    FetchContent_Declare(implot
        GIT_REPOSITORY https://github.com/epezent/implot.git
        GIT_TAG ${IMBIND_IMPLOT_TAG}
        GIT_SHALLOW TRUE
    )
    FetchContent_GetProperties(implot)
    if(NOT implot_POPULATED)
        FetchContent_Populate(implot)
    endif()

    list(APPEND IMBIND_SOURCES
        "${IMGUI_DIR}/misc/freetype/imgui_freetype.cpp"
        "${implot_SOURCE_DIR}/implot.cpp"
        "${implot_SOURCE_DIR}/implot_items.cpp"
        "${CMAKE_CURRENT_SOURCE_DIR}/src/imbindings_desktop.cpp"
    )
endif()

function(imbind_configure_library target)
    target_include_directories(${target} PUBLIC
        $<BUILD_INTERFACE:${CMAKE_CURRENT_SOURCE_DIR}/include>
        $<BUILD_INTERFACE:${IMGUI_DIR}>
        $<INSTALL_INTERFACE:include>
    )
    # Quoted form so the compiler receives the header name, including the quotes.
    target_compile_definitions(${target} PUBLIC "IMGUI_USER_CONFIG=\"imconfig_bindings.h\"")
    if(MSVC)
        target_compile_options(${target} PRIVATE /W3 /Zc:wchar_t /EHsc)
    else()
        # Emscripten's default char is unsigned. Desktop ABIs we target use signed
        # char. Force signed char so a `char` field has the same value range everywhere.
        # Size is 1 either way; this is about values, not padding.
        target_compile_options(${target} PRIVATE -Wall -Wextra -Wno-unused-parameter -fsigned-char)
    endif()
    if(UNIX AND NOT APPLE AND NOT EMSCRIPTEN)
        target_link_libraries(${target} PUBLIC m)
    endif()
endfunction()

add_library(imgui STATIC ${IMBIND_SOURCES})
add_library(Brutal::imgui ALIAS imgui)
imbind_configure_library(imgui)
set_target_properties(imgui PROPERTIES
    OUTPUT_NAME "imgui"
    DEBUG_POSTFIX ""
)
if(MSVC)
    # NativeAOT links libcmt and then forces ucrt.dll. A /MD archive embeds
    # MSVCRT and the publish warns LNK4098.
    set_property(TARGET imgui PROPERTY MSVC_RUNTIME_LIBRARY "MultiThreaded$<$<CONFIG:Debug>:Debug>")
endif()

if(NOT EMSCRIPTEN)
    foreach(imbind_target imgui)
        target_include_directories(${imbind_target} PRIVATE
            "${IMGUI_DIR}/misc/freetype"
            "${implot_SOURCE_DIR}"
        )
        target_link_libraries(${imbind_target} PRIVATE freetype)
        target_compile_definitions(${imbind_target} PRIVATE IMBIND_HAS_FREETYPE IMBIND_HAS_IMPLOT)
    endforeach()
endif()

install(TARGETS imgui ARCHIVE DESTINATION "native/${IMBIND_RID}")

if(IMBIND_BUILD_SHARED AND NOT EMSCRIPTEN)
    add_library(imgui_shared SHARED ${IMBIND_SOURCES})
    imbind_configure_library(imgui_shared)
    set_target_properties(imgui_shared PROPERTIES
        OUTPUT_NAME "imgui"
        # Keep the import library out of the static archive's name on Windows.
        ARCHIVE_OUTPUT_NAME "imgui_import"
        DEBUG_POSTFIX ""
        WINDOWS_EXPORT_ALL_SYMBOLS ON
    )
    if(MSVC)
        set_property(TARGET imgui_shared PROPERTY MSVC_RUNTIME_LIBRARY "MultiThreaded$<$<CONFIG:Debug>:Debug>")
    endif()
    target_include_directories(imgui_shared PRIVATE
        "${IMGUI_DIR}/misc/freetype"
        "${implot_SOURCE_DIR}"
    )
    target_link_libraries(imgui_shared PRIVATE freetype)
    target_compile_definitions(imgui_shared PRIVATE IMBIND_HAS_FREETYPE IMBIND_HAS_IMPLOT)
    install(TARGETS imgui_shared
        RUNTIME DESTINATION "native/${IMBIND_RID}"
        LIBRARY DESTINATION "native/${IMBIND_RID}"
        ARCHIVE DESTINATION "native/${IMBIND_RID}/import"
    )
endif()

install(FILES
    "${IMGUI_DIR}/imgui.h"
    "${IMGUI_DIR}/imgui_internal.h"
    "${IMGUI_DIR}/imconfig.h"
    "${IMGUI_DIR}/imstb_rectpack.h"
    "${IMGUI_DIR}/imstb_textedit.h"
    "${IMGUI_DIR}/imstb_truetype.h"
    "${IMGUI_DIR}/LICENSE.txt"
    "${CMAKE_CURRENT_SOURCE_DIR}/include/imconfig_bindings.h"
    "${CMAKE_CURRENT_SOURCE_DIR}/include/imbindings_api.h"
    DESTINATION include
)

install(FILES
    "${CMAKE_CURRENT_SOURCE_DIR}/../Brutal.ImGui/buildTransitive/LiteboxNZ.Brutal.ImGui.targets"
    "${CMAKE_CURRENT_SOURCE_DIR}/../Brutal.ImGui/buildTransitive/LiteboxNZ.Brutal.ImGui.Ahwoo.targets"
    DESTINATION buildTransitive
)

if(IMBIND_BUILD_PROBE)
    add_executable(imgui_layout_probe "${CMAKE_CURRENT_SOURCE_DIR}/src/layout_probe.cpp")
    target_link_libraries(imgui_layout_probe PRIVATE imgui)
    target_compile_definitions(imgui_layout_probe PRIVATE "IMBIND_RID=\"${IMBIND_RID}\"")
    if(IMBIND_IMGUI_GIT)
        target_compile_definitions(imgui_layout_probe PRIVATE "IMBIND_IMGUI_GIT=\"${IMBIND_IMGUI_GIT}\"")
    endif()

    if(MSVC)
        target_compile_options(imgui_layout_probe PRIVATE /W3 /EHsc)
        set_property(TARGET imgui_layout_probe PROPERTY MSVC_RUNTIME_LIBRARY "MultiThreaded$<$<CONFIG:Debug>:Debug>")
    else()
        target_compile_options(imgui_layout_probe PRIVATE -Wall -Wno-invalid-offsetof -fsigned-char)
    endif()

    if(WIN32)
        # imgui.cpp pulls clipboard, shell, and IME. MSVC auto-links these via
        # pragma comment; MinGW and clang do not.
        target_link_libraries(imgui_layout_probe PRIVATE user32 imm32 shell32)
    endif()

    set(_probe_json "${CMAKE_BINARY_DIR}/layout.json")
    if(EMSCRIPTEN)
        # The probe writes layout.json through fopen. NODERAWFS lets that hit
        # the host filesystem when the wasm is launched under node.
        target_link_options(imgui_layout_probe PRIVATE "-sNODERAWFS=1" "-sEXIT_RUNTIME=1")
        find_program(IMBIND_NODE node REQUIRED)
        add_custom_command(TARGET imgui_layout_probe POST_BUILD
            COMMAND "${IMBIND_NODE}" "$<TARGET_FILE:imgui_layout_probe>" "${_probe_json}"
            BYPRODUCTS "${_probe_json}"
            VERBATIM
        )
    else()
        add_custom_command(TARGET imgui_layout_probe POST_BUILD
            COMMAND "$<TARGET_FILE:imgui_layout_probe>" "${_probe_json}"
            BYPRODUCTS "${_probe_json}"
            VERBATIM
        )
    endif()

    install(FILES "${_probe_json}" DESTINATION layout RENAME "${IMBIND_RID}.json")
endif()
