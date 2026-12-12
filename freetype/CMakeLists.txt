cmake_minimum_required(VERSION 3.20)

# FreeType 2.13.3 for the desktop RIDs. The ImGui desktop library links the static
# archive. This project also installs a shared library a JIT host can load.
# browser-wasm does not build FreeType.
#
#   cmake -S . -B build -DCMAKE_BUILD_TYPE=Release -DFREETYPE_RID=win-x64
#   cmake --install build --config Release --prefix dist
#
# Configure builds both libraries. Install layout:
#   native/<rid>/     static archive and shared library
#   include/          FreeType headers

project(BrutalFreeType LANGUAGES C)

set(FREETYPE_TAG "VER-2-13-3")
set(FREETYPE_RID "" CACHE STRING "win-x64, linux-x64, osx-x64, osx-arm64")
if(NOT FREETYPE_RID)
    if(WIN32)
        set(FREETYPE_RID "win-x64")
    elseif(APPLE)
        if(CMAKE_OSX_ARCHITECTURES MATCHES "x86_64" OR CMAKE_SYSTEM_PROCESSOR MATCHES "^(x86_64|amd64|AMD64)$")
            set(FREETYPE_RID "osx-x64")
        else()
            set(FREETYPE_RID "osx-arm64")
        endif()
    else()
        set(FREETYPE_RID "linux-x64")
    endif()
endif()

include(FetchContent)
if(POLICY CMP0169)
    cmake_policy(SET CMP0169 OLD)
endif()

set(FT_SOURCE "${CMAKE_BINARY_DIR}/freetype-src")
if(NOT EXISTS "${FT_SOURCE}/CMakeLists.txt")
    FetchContent_Declare(freetype_src
        GIT_REPOSITORY https://github.com/freetype/freetype.git
        GIT_TAG ${FREETYPE_TAG}
        GIT_SHALLOW TRUE
        SOURCE_DIR "${FT_SOURCE}"
    )
    FetchContent_Populate(freetype_src)
endif()

function(brutal_build_freetype shared binary prefix)
    set(runtime "MultiThreaded")
    if(shared)
        set(runtime "MultiThreadedDLL")
    endif()
    set(extra_args "")
    if(APPLE AND CMAKE_OSX_ARCHITECTURES)
        list(APPEND extra_args "-DCMAKE_OSX_ARCHITECTURES=${CMAKE_OSX_ARCHITECTURES}")
    endif()
    execute_process(
        COMMAND "${CMAKE_COMMAND}" -S "${FT_SOURCE}" -B "${binary}"
            -DCMAKE_BUILD_TYPE=Release
            -DCMAKE_INSTALL_PREFIX=${prefix}
            -DCMAKE_MSVC_RUNTIME_LIBRARY=${runtime}
            -DBUILD_SHARED_LIBS=${shared}
            -DFT_DISABLE_ZLIB=ON
            -DFT_DISABLE_BZIP2=ON
            -DFT_DISABLE_PNG=ON
            -DFT_DISABLE_HARFBUZZ=ON
            -DFT_DISABLE_BROTLI=ON
            ${extra_args}
        RESULT_VARIABLE configure_result
        COMMAND_ERROR_IS_FATAL ANY
    )
    execute_process(
        COMMAND "${CMAKE_COMMAND}" --build "${binary}" --config Release
        RESULT_VARIABLE build_result
        COMMAND_ERROR_IS_FATAL ANY
    )
    execute_process(
        COMMAND "${CMAKE_COMMAND}" --install "${binary}" --config Release
        RESULT_VARIABLE install_result
        COMMAND_ERROR_IS_FATAL ANY
    )
endfunction()

set(FT_STATIC_PREFIX "${CMAKE_BINARY_DIR}/prefix-static")
set(FT_SHARED_PREFIX "${CMAKE_BINARY_DIR}/prefix-shared")
brutal_build_freetype(OFF "${CMAKE_BINARY_DIR}/static" "${FT_STATIC_PREFIX}")
brutal_build_freetype(ON "${CMAKE_BINARY_DIR}/shared" "${FT_SHARED_PREFIX}")

set(FT_OUT "${CMAKE_BINARY_DIR}/native/${FREETYPE_RID}")
file(MAKE_DIRECTORY "${FT_OUT}")

# Shared first, static second, so a Windows import library does not replace freetype.lib.
file(GLOB_RECURSE FT_SHARED_LIBS "${FT_SHARED_PREFIX}/*freetype*")
file(GLOB_RECURSE FT_STATIC_LIBS "${FT_STATIC_PREFIX}/*freetype*")
foreach(lib ${FT_SHARED_LIBS} ${FT_STATIC_LIBS})
    if(NOT IS_DIRECTORY "${lib}")
        get_filename_component(lib_name "${lib}" NAME)
        # Skip pkg-config and libtool metadata.
        if(lib_name MATCHES "\\.(pc|la|cmake)$" OR lib_name MATCHES "freetype-config")
            continue()
        endif()
        file(COPY "${lib}" DESTINATION "${FT_OUT}")
    endif()
endforeach()

install(DIRECTORY "${FT_OUT}/" DESTINATION "native/${FREETYPE_RID}")
install(DIRECTORY "${FT_STATIC_PREFIX}/include/" DESTINATION "include")
