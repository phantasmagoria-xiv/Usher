using Usher.Layout;

namespace Usher.Finding;

internal enum Certainty
{
    // Read from ImGui's own record of where the thing is, or from the plugin's mark on it.
    Exact,

    // Where the tutorial file says it should be.
    Hint,

    // Only the window or page it is in.
    Around,
}

// What looking for a target came back with: where it is and how sure that is, or what the player has to do before it
// can be found. The room is the whole window the target is in, which the callout tries to keep clear of. The note is
// what the file says about finding it this way.
internal readonly record struct Sighting(Box? Box, Certainty Certainty, uint Id, bool IsSelected, string? Missing, Box? Room, string? Note = null)
{
    public static Sighting Nowhere => default;

    public static Sighting At(Box box, Box? room, Certainty certainty = Certainty.Exact, uint id = 0, bool isSelected = false) =>
        new(box, certainty, id, isSelected, null, room);

    public static Sighting Lacking(string missing) => new(null, Certainty.Around, 0, false, missing, null);
}
