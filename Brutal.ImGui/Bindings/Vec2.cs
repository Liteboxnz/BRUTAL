namespace Brutal.ImGuiApi;

/// <summary>
/// Two floats owned by C#. This is not the native <c>ImVec2</c> and is never passed as a struct.
/// </summary>
public readonly struct Vec2
{
    public float X { get; }
    public float Y { get; }

    public Vec2(float x, float y)
    {
        X = x;
        Y = y;
    }
}
