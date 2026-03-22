using System.Numerics;
using Usher.Tutorials;

namespace Usher.Layout;

internal static class RegionMaths
{
    // The anchor names a corner, an edge or the middle of the window, and the same point of the region is put there.
    // Offsets run into the window from an anchored edge, and right and down where the anchor is in the middle.
    public static Box Place(Box window, Region region, float scale)
    {
        var size = new Vector2(region.Width, region.Height) * scale;
        var offset = new Vector2(region.X, region.Y) * scale;
        var (across, down) = region.Anchor switch
        {
            Anchor.TopLeft => (0f, 0f),
            Anchor.Top => (0.5f, 0f),
            Anchor.TopRight => (1f, 0f),
            Anchor.Left => (0f, 0.5f),
            Anchor.Centre => (0.5f, 0.5f),
            Anchor.Right => (1f, 0.5f),
            Anchor.BottomLeft => (0f, 1f),
            Anchor.Bottom => (0.5f, 1f),
            _ => (1f, 1f),
        };
        var inwards = new Vector2(across == 1f ? -1f : 1f, down == 1f ? -1f : 1f);
        var point = window.Min + (window.Size * new Vector2(across, down)) + (offset * inwards);
        return Box.At(point - (size * new Vector2(across, down)), size);
    }
}
