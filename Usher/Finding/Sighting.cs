using Usher.Layout;

namespace Usher.Finding;

internal enum Certainty
{
    // Read from ImGui's own record of where the thing is.
    Exact,

    // Worked out from where the mouse has been while it was over the thing. Roughly right, and it gets better.
    Learned,

    // Where the tutorial file says it should be, or only the window it is in.
    Hint,
}

// What looking for a target came back with: where it is and how sure that is, or what the player has to do before it
// can be found.
internal readonly record struct Sighting(Box? Box, Certainty Certainty, uint Id, bool IsSelected, string? Missing)
{
    public static Sighting Nowhere => default;

    public static Sighting At(Box box, Certainty certainty = Certainty.Exact, uint id = 0, bool isSelected = false) =>
        new(box, certainty, id, isSelected, null);

    public static Sighting Lacking(string missing) => new(null, Certainty.Hint, 0, false, missing);
}
