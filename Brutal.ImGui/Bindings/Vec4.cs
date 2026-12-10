namespace Brutal.ImGuiApi;

/// <summary>
/// Four floats owned by C#. This is not the native <c>ImVec4</c> and is never passed as a struct.
/// </summary>
public readonly struct Vec4
{
    public float X { get; }
    public float Y { get; }
    public float Z { get; }
    public float W { get; }

    public Vec4(float x, float y, float z, float w)
    {
        X = x;
        Y = y;
        Z = z;
        W = w;
    }
}
