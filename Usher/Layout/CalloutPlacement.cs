using System.Numerics;
using Usher.Tutorials;

namespace Usher.Layout;

internal enum Side
{
    None,
    Above,
    Below,
    Left,
    Right,
}

// Where the callout's top left corner goes, and which side of the target that is.
internal readonly record struct Placed(Vector2 Corner, Side Side);

internal static class CalloutPlacement
{
    public static Placed Place(Box? target, Vector2 card, Box screen, Placement wanted, float gap)
    {
        if (target is not { } box)
        {
            return new(Resting(card, screen), Side.None);
        }

        Side[] order = wanted switch
        {
            Placement.Above => [Side.Above, Side.Below, Side.Right, Side.Left],
            Placement.Left => [Side.Left, Side.Right, Side.Below, Side.Above],
            Placement.Right => [Side.Right, Side.Left, Side.Below, Side.Above],
            _ => [Side.Below, Side.Above, Side.Right, Side.Left],
        };

        // With no room on any side the callout has to cover part of the target, so it takes the side that covers least.
        var side = order.Where(side => RoomOn(box, screen, side) >= Along(card, side) + gap)
            .DefaultIfEmpty(order.MaxBy(side => RoomOn(box, screen, side)))
            .First();
        return new(Box.At(Beside(box, card, side, gap), card).MovedInto(screen).Min, side);
    }

    // With nothing to point at, the callout waits low in the middle, clear of most windows.
    private static Vector2 Resting(Vector2 card, Box screen) =>
        new(screen.Centre.X - (card.X / 2f), screen.Min.Y + (screen.Size.Y * 0.7f) - (card.Y / 2f));

    private static float Along(Vector2 card, Side side) => side is Side.Above or Side.Below ? card.Y : card.X;

    private static float RoomOn(Box box, Box screen, Side side) => side switch
    {
        Side.Above => box.Min.Y - screen.Min.Y,
        Side.Below => screen.Max.Y - box.Max.Y,
        Side.Left => box.Min.X - screen.Min.X,
        _ => screen.Max.X - box.Max.X,
    };

    private static Vector2 Beside(Box box, Vector2 card, Side side, float gap) => side switch
    {
        Side.Above => new(box.Centre.X - (card.X / 2f), box.Min.Y - gap - card.Y),
        Side.Below => new(box.Centre.X - (card.X / 2f), box.Max.Y + gap),
        Side.Left => new(box.Min.X - gap - card.X, box.Centre.Y - (card.Y / 2f)),
        _ => new(box.Max.X + gap, box.Centre.Y - (card.Y / 2f)),
    };
}
