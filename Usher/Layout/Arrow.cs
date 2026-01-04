using System.Numerics;

namespace Usher.Layout;

internal readonly record struct Arrow(Vector2 Tip, Vector2 Left, Vector2 Right)
{
    // An arrowhead in the gap between the callout and the target, its tip towards the target. Away is how far it has
    // stepped back from the target, which is what makes it bob.
    public static Arrow? Towards(Box target, Side side, float length, float away)
    {
        var (from, outwards) = side switch
        {
            Side.Above => (new Vector2(target.Centre.X, target.Min.Y), -Vector2.UnitY),
            Side.Below => (new Vector2(target.Centre.X, target.Max.Y), Vector2.UnitY),
            Side.Left => (new Vector2(target.Min.X, target.Centre.Y), -Vector2.UnitX),
            Side.Right => (new Vector2(target.Max.X, target.Centre.Y), Vector2.UnitX),
            _ => (Vector2.Zero, Vector2.Zero),
        };
        if (outwards == Vector2.Zero)
        {
            return null;
        }

        var tip = from + (outwards * away);
        var back = tip + (outwards * length);
        var across = new Vector2(outwards.Y, outwards.X) * (length * 0.6f);
        return new(tip, back - across, back + across);
    }
}
