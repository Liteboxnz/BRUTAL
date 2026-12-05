using System.Text;

namespace Brutal.WebGpuApi;

/// <summary>
/// A UTF-8 buffer whose pointer stays valid until <see cref="Dispose"/>.
/// WebGPU copies string views during the call that receives them, so this only has to
/// outlive that call.
/// </summary>
public unsafe ref struct Utf8
{
    nint _memory;

    public WGPUStringView View { get; }

    public Utf8(string? text)
    {
        if (text is null)
        {
            View = new WGPUStringView();
            return;
        }

        var count = Encoding.UTF8.GetByteCount(text);
        _memory = (nint)NativeMemory.Alloc((nuint)count + 1);
        Encoding.UTF8.GetBytes(text, new Span<byte>((void*)_memory, count));
        ((byte*)_memory)[count] = 0;
        View = new WGPUStringView { Data = (byte*)_memory, Length = (nuint)count };
    }

    public void Dispose()
    {
        if (_memory == 0)
            return;
        NativeMemory.Free((void*)_memory);
        _memory = 0;
    }

    public static string ToManaged(WGPUStringView view)
    {
        if (view.Data is null || view.Length == 0)
            return "";

        var length = view.Length == nuint.MaxValue ? CStringLength(view.Data) : (int)view.Length;
        return Encoding.UTF8.GetString(view.Data, length);
    }

    static int CStringLength(byte* data)
    {
        var length = 0;
        while (data[length] != 0)
            length++;
        return length;
    }
}
