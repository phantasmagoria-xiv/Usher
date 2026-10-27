using System.Numerics;

namespace Usher.Layout;

// A rectangle on the screen, in ImGui's pixels.
internal readonly record struct Box(Vector2 Min, Vector2 Max)
{
    public Vector2 Size => Max - Min;

    public Vector2 Centre => (Min + Max) / 2f;

    public bool IsEmpty => Max.X <= Min.X || Max.Y <= Min.Y;

    public float Area => IsEmpty ? 0f : Size.X * Size.Y;

    public static Box At(Vector2 corner, Vector2 size) => new(corner, corner + size);

    public Box Grown(float by) => new(Min - new Vector2(by), Max + new Vector2(by));

    public Box MovedBy(Vector2 by) => new(Min + by, Max + by);

    public bool Contains(Vector2 point) => point.X >= Min.X && point.X < Max.X && point.Y >= Min.Y && point.Y < Max.Y;

    public bool Overlaps(Box other) => !Within(other).IsEmpty;

    // The part of this box that is inside the other. Empty when they don't touch.
    public Box Within(Box other) => new(Vector2.Max(Min, other.Min), Vector2.Min(Max, other.Max));

    // Slid, not shrunk, until it is inside the room. A box bigger than the room keeps its top left corner in it.
    public Box MovedInto(Box room)
    {
        var corner = Vector2.Max(room.Min, Vector2.Min(Min, room.Max - Size));
        return At(corner, Size);
    }
}
