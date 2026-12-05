/*
 * HelloWebGpu
 *
 * Creates a WebGPU instance, requests an adapter and a device, and prints the adapter.
 * Nothing is drawn, so no window is needed. See Demo/DemoWebGpu.cs for a triangle.
 *
 * Desktop needs a webgpu.h shared library next to this app or next to Brutal.WebGPU.dll.
 * wgpu-native (wgpu_native.dll / libwgpu_native.so / libwgpu_native.dylib) is the one these
 * samples are written against. Dawn is fine when it exports the same names.
 */

#:property AllowUnsafeBlocks=true
#:project ../../Brutal.WebGPU/Brutal.WebGPU.csproj

using Brutal.WebGpuApi;

using var instance = Instance.Create();
using var adapter = instance.RequestAdapter();
Console.WriteLine(adapter.Info());
using var device = adapter.RequestDevice(instance);
Console.WriteLine($"device {device.Handle.Handle}");
