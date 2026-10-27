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
    // The room is the window the target is in. A callout right next to a small target would sit on top of the rest of
    // that window, so it also tries standing clear of the whole window, level with the target.
    public static Placed Place(Box? target, Box? room, Vector2 card, Box screen, Placement wanted, float gap)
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
        var around = room ?? box;
        var places = order.Select(side => (Side: side, Card: Beside(box, box, card, side, gap, screen)))
            .Concat(order.Select(side => (Side: side, Card: Beside(box, around, card, side, gap, screen))))
            .Where(place => !place.Card.Overlaps(box))
            .ToArray();
        if (places.Length == 0)
        {
            // With no room on any side the callout has to cover part of the target, so it takes the side that covers least.
            var roomiest = order.MaxBy(side => RoomOn(box, screen, side));
            return new(Beside(box, box, card, roomiest, gap, screen).Min, roomiest);
        }

        // The side the file asks for is kept when it fits at all. Otherwise the place that hides least of the window
        // wins, and the nearest of those that hide about as little.
        var asked = places.Where(place => wanted != Placement.Auto && place.Side == order[0]).ToArray();
        var best = (asked.Length > 0 ? asked : places)
            .OrderBy(place => MathF.Round(place.Card.Within(around).Area / (card.X * card.Y) * 10f))
            .ThenBy(place => Vector2.Distance(place.Card.Centre, box.Centre))
            .First();
        return new(best.Card.Min, best.Side);
    }

    // With nothing to point at, the callout waits low in the middle, clear of most windows.
    private static Vector2 Resting(Vector2 card, Box screen) =>
        new(screen.Centre.X - (card.X / 2f), screen.Min.Y + (screen.Size.Y * 0.7f) - (card.Y / 2f));

    private static float RoomOn(Box box, Box screen, Side side) => side switch
    {
        Side.Above => box.Min.Y - screen.Min.Y,
        Side.Below => screen.Max.Y - box.Max.Y,
        Side.Left => box.Min.X - screen.Min.X,
        _ => screen.Max.X - box.Max.X,
    };

    // Level with the target, and past the edge of whatever it has to clear. Slid back onto the screen if it falls off.
    private static Box Beside(Box box, Box clear, Vector2 card, Side side, float gap, Box screen)
    {
        var corner = side switch
        {
            Side.Above => new Vector2(box.Centre.X - (card.X / 2f), clear.Min.Y - gap - card.Y),
            Side.Below => new Vector2(box.Centre.X - (card.X / 2f), clear.Max.Y + gap),
            Side.Left => new Vector2(clear.Min.X - gap - card.X, box.Centre.Y - (card.Y / 2f)),
            _ => new Vector2(clear.Max.X + gap, box.Centre.Y - (card.Y / 2f)),
        };
        return Box.At(corner, card).MovedInto(screen);
    }
}
