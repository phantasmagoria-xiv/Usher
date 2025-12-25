namespace Usher.Layout;

internal static class Dimming
{
    // The screen with the holes cut out, as rectangles that don't overlap. One hole leaves four: above, below, left and right.
    public static IReadOnlyList<Box> Around(Box screen, params Box[] holes)
    {
        IEnumerable<Box> shade = [screen];
        foreach (var hole in holes)
        {
            shade = shade.SelectMany(piece => Without(piece, hole)).ToArray();
        }

        return [.. shade];
    }

    private static IEnumerable<Box> Without(Box piece, Box hole)
    {
        var cut = hole.Within(piece);
        if (cut.IsEmpty)
        {
            return [piece];
        }

        Box[] around =
        [
            new(piece.Min, new(piece.Max.X, cut.Min.Y)),
            new(new(piece.Min.X, cut.Max.Y), piece.Max),
            new(new(piece.Min.X, cut.Min.Y), new(cut.Min.X, cut.Max.Y)),
            new(new(cut.Max.X, cut.Min.Y), new(piece.Max.X, cut.Max.Y)),
        ];
        return around.Where(part => !part.IsEmpty);
    }
}
