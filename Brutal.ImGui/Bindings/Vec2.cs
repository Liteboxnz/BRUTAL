using Brutal.Numerics;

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

    public static implicit operator Vec2(float2 value) => new(value.X, value.Y);

    public static implicit operator float2(Vec2 value) => new(value.X, value.Y);

    public static float2 operator -(Vec2 left, Vec2 right) => new(left.X - right.X, left.Y - right.Y);
}
