# LiteboxNZ.Brutal WebGPU packages

Unofficial packages for WebGPU and browser-wasm on top of [BRUTAL](https://github.com/ahwootech/BRUTAL). Ahwoo supports the desktop libraries. These packages are published separately from this fork.

Web builds require the .NET 11 wasm workload. Target `net11.0-browser` with the `browser-wasm` runtime identifier. The .NET 11 workload ships Emscripten 6 and the `emdawnwebgpu` port, which matches these bindings. The .NET 10 wasm workload's `-sUSE_WEBGPU` port is the previous header. Desktop WebGPU can stay on .NET 10.

```xml
<PackageReference Include="LiteboxNZ.Brutal.Glfw" Version="0.1.0-preview.1" />
<PackageReference Include="LiteboxNZ.Brutal.WebGPU" Version="0.1.0-preview.2" />
<PackageReference Include="LiteboxNZ.Brutal.ImGui.WebGpu" Version="0.1.0-preview.4" />
<PackageReference Include="LiteboxNZ.Brutal.OpenAL" Version="0.1.0-preview.1" />
```

Official Core and Numerics stay on the Ahwoo packages. Dear ImGui in this fork is `Brutal.ImGui`: docking branch 1.93.2, one native build for win-x64, linux-x64, osx-x64, osx-arm64, and browser-wasm. The C# types live in `Brutal.ImGuiApi` and call the native C API, so pointer-sized fields are not mirrored in C#.

`LiteboxNZ.Brutal.Glfw` is the browser-capable GLFW build. It keeps the `Brutal.Glfw` assembly name and removes `Ahwoo.BRUTAL.Glfw` / `Ahwoo.Brutal.Glfw` from the compile and copy-local set, so the browser static constructor is the one that runs. Drop this package after Ahwoo ships those guards.

`LiteboxNZ.Brutal.WebGPU` is the WebGPU binding generated from `webgpu.h`.

`LiteboxNZ.Brutal.ImGui.WebGpu` is the WebGPU renderer and the GLFW platform layer. It references `Brutal.ImGui`. The native library is built with the `Build ImGui` workflow, or locally:

```sh
cmake -S imgui -B imgui/build -DCMAKE_BUILD_TYPE=Release
cmake --build imgui/build --config Release
cmake --install imgui/build --config Release --prefix imgui/dist
```

Browser-wasm uses the same tree with `emcmake` and `-DIMBIND_RID=browser-wasm`. `Brutal.ImGui/buildTransitive/LiteboxNZ.Brutal.ImGui.targets` links the result: a shared library for a JIT `dotnet run`, a static archive for NativeAOT, and `libimgui.a` for `browser-wasm`. The wasm P/Invoke module name is `imgui`.

`LiteboxNZ.Brutal.OpenAL` is the browser-capable OpenAL build. It keeps the `Brutal.OpenAl` assembly name and removes `Ahwoo.BRUTAL.OpenAl` / `Ahwoo.Brutal.OpenAl` from the compile and copy-local set, so the browser loader is the one that runs. Desktop builds still use `Ahwoo.BRUTAL.OpenAl.Native`. On `browser-wasm` the package links Emscripten's OpenAL port (`-lopenal`) and registers the `openal` wasm P/Invoke module. That port implements the core playback API on Web Audio. EFX entry points are not in the port.

A browser app still links GLFW and WebGPU with Emscripten (`-sUSE_GLFW=3 --use-port=emdawnwebgpu`) and registers the `glfw`, `webgpu`, `emscripten`, and `imgui` wasm P/Invoke modules before the managed-to-native table is generated. Import `Brutal.ImGui/buildTransitive/LiteboxNZ.Brutal.ImGui.targets`. In this repo that file finds `imgui/dist/native`. Inside the packed `LiteboxNZ.Brutal.ImGui` package it finds `native/`. Official Core throws from `Platform` on browser-wasm.
