using System.Runtime.CompilerServices;
using System.Text;

namespace Brutal.ImGuiApi;

/// <summary>
/// UTF-8 text for one frame. <see cref="Storage.Reset"/> drops every interpolated string from the previous frame.
/// A <c>u8</c> literal is stored as a span and is not copied.
/// </summary>
public ref struct ImString
{
    private ReadOnlySpan<byte> _bytes;

    public ImString(ReadOnlySpan<byte> value) => _bytes = value;

    public static Storage SharedStorage { get; } = new();

    public ReadOnlySpan<byte> Bytes => _bytes;

    public static implicit operator ImString(ReadOnlySpan<byte> value) => new(value);

    public static implicit operator ImString(string value) => new(SharedStorage.Add(Encoding.UTF8.GetBytes(value)));

    public static implicit operator ReadOnlySpan<byte>(ImString value) => value._bytes;

    public class Storage
    {
        private byte[] _buffer = new byte[64 * 1024];
        private int _used;

        public void Reset() => _used = 0;

        public ReadOnlySpan<byte> Add(ReadOnlySpan<byte> value)
        {
            var needed = value.Length + 1;
            if (_used + needed > _buffer.Length)
                _buffer = new byte[Math.Max(_buffer.Length * 2, _used + needed)];
            value.CopyTo(_buffer.AsSpan(_used));
            _buffer[_used + value.Length] = 0;
            var span = _buffer.AsSpan(_used, value.Length);
            _used += needed;
            return span;
        }
    }

    [InterpolatedStringHandler]
    public ref struct ImStringInterpolatedStringHandler
    {
        private readonly StringBuilder _builder;

        public ImStringInterpolatedStringHandler(int literalLength, int formattedCount)
        {
            _builder = new StringBuilder(literalLength);
        }

        public void AppendLiteral(string value) => _builder.Append(value);

        public void AppendFormatted<T>(T value) => _builder.Append(value);

        public ReadOnlySpan<byte> Bytes => SharedStorage.Add(Encoding.UTF8.GetBytes(_builder.ToString()));
    }

    public ImString(ref ImStringInterpolatedStringHandler handler) => _bytes = handler.Bytes;
}
