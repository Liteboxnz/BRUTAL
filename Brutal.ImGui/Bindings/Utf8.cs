namespace Brutal.ImGuiApi;

internal static class Utf8
{
    /// <summary>
    /// Copies <paramref name="text"/> into <paramref name="buffer"/> and writes a trailing 0.
    /// Dear ImGui labels are C strings. A C# <c>u8</c> literal is not null-terminated.
    /// </summary>
    public static unsafe int Terminate(ReadOnlySpan<byte> text, Span<byte> buffer)
    {
        if (buffer.Length < text.Length + 1)
            throw new ArgumentException("UTF-8 buffer is too small for the text and its terminator.", nameof(buffer));
        text.CopyTo(buffer);
        buffer[text.Length] = 0;
        return text.Length;
    }
}
