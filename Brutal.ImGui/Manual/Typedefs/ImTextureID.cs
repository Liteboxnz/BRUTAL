namespace Brutal.ImGuiApi;

/// <summary>
/// Low-level texture handle. Dear ImGui has stored this as <c>ImU64</c> since 1.91.4,
/// so the value is 8 bytes on both ABIs and <see cref="ImTextureRef"/> stays 16 bytes.
/// Pointer-sized handles are zero-extended into that 64-bit slot.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public record struct ImTextureID(ulong Value)
{
    // Special 'invalid' default defined by ImGui
    public static readonly ImTextureID Invalid = new(0);

    public ImTextureID(nint value)
        : this((ulong)(nuint)value) { }

    public static implicit operator ulong(ImTextureID value) => value.Value;

    public static implicit operator ImTextureID(ulong value) => new(value);

    public static explicit operator nint(ImTextureID value) => (nint)value.Value;

    public static explicit operator ImTextureID(nint value) => new(value);
}
