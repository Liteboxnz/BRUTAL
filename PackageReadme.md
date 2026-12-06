# LiteboxNZ.Brutal WebGPU packages

Unofficial packages for WebGPU and browser-wasm on top of [BRUTAL](https://github.com/ahwootech/BRUTAL). Ahwoo supports the desktop libraries. These packages are published separately from this fork.

Web builds require the .NET 11 wasm workload. Target `net11.0-browser` with the `browser-wasm` runtime identifier. The .NET 11 workload ships Emscripten 6 and the `emdawnwebgpu` port, which matches these bindings. The .NET 10 wasm workload's `-sUSE_WEBGPU` port is the previous header. Desktop WebGPU can stay on .NET 10.

```xml
<PackageReference Include="LiteboxNZ.Brutal.Glfw" Version="0.1.0-preview.1" />
<PackageReference Include="LiteboxNZ.Brutal.WebGPU" Version="0.1.0-preview.2" />
<PackageReference Include="LiteboxNZ.Brutal.ImGui.WebGpu" Version="0.1.0-preview.3" />
<PackageReference Include="LiteboxNZ.Brutal.OpenAL" Version="0.1.0-preview.1" />
```

Official Core, Numerics, ImGui, and ImGui.Backends stay on the Ahwoo packages.

`LiteboxNZ.Brutal.Glfw` is the browser-capable GLFW build. It keeps the `Brutal.Glfw` assembly name and removes `Ahwoo.BRUTAL.Glfw` / `Ahwoo.Brutal.Glfw` from the compile and copy-local set, so the browser static constructor is the one that runs. Drop this package after Ahwoo ships those guards.

`LiteboxNZ.Brutal.WebGPU` is the WebGPU binding generated from `webgpu.h`.

`LiteboxNZ.Brutal.ImGui.WebGpu` adds the WebGPU ImGui renderer. It loads beside `Ahwoo.Brutal.ImGui.Backends`. On `browser-wasm` the package links a static Dear ImGui library (`imgui.a`, 1.92.2 docking) and the wasm P/Invoke module name is `imgui`, which is what the managed bindings import. Without that library the first ImGui call throws `DllNotFoundException`.

`LiteboxNZ.Brutal.OpenAL` is the browser-capable OpenAL build. It keeps the `Brutal.OpenAl` assembly name and removes `Ahwoo.BRUTAL.OpenAl` / `Ahwoo.Brutal.OpenAl` from the compile and copy-local set, so the browser loader is the one that runs. Desktop builds still use `Ahwoo.BRUTAL.OpenAl.Native`. On `browser-wasm` the package links Emscripten's OpenAL port (`-lopenal`) and registers the `openal` wasm P/Invoke module. That port implements the core playback API on Web Audio. EFX entry points are not in the port.

A browser app still links GLFW and WebGPU with Emscripten (`-sUSE_GLFW=3 --use-port=emdawnwebgpu`) and registers the `glfw`, `webgpu`, and `emscripten` wasm P/Invoke modules before the managed-to-native table is generated. Official Core throws from `Platform` on browser-wasm. ImGui's own native library is linked by this package.
