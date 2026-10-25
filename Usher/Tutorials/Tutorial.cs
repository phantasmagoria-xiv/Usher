namespace Usher.Tutorials;

internal enum TargetKind
{
    Window,
    Tab,
    Item,
    Region,
    Mark,
}

internal enum WindowPart
{
    Whole,
    TitleBar,
}

internal enum Anchor
{
    TopLeft,
    Top,
    TopRight,
    Left,
    Centre,
    Right,
    BottomLeft,
    Bottom,
    BottomRight,
}

internal enum Placement
{
    Auto,
    Above,
    Below,
    Left,
    Right,
}

internal enum AdvanceOn
{
    Next,
    Click,
    WindowOpens,
    WindowCloses,
    TabSelected,
    Found,
}

// One tutorial file. The names here are the names in the file.
internal sealed record Tutorial
{
    public string Id { get; init; } = string.Empty;

    public string Title { get; init; } = string.Empty;

    public string Plugin { get; init; } = string.Empty;

    public string? Description { get; init; }

    // Where it comes in the list among the plugin's tutorials, lowest first. Those with the same number go by title.
    public int Order { get; init; }

    public IReadOnlyList<Step> Steps { get; init; } = [];
}

internal sealed record Step
{
    public string Title { get; init; } = string.Empty;

    public string Body { get; init; } = string.Empty;

    // A step with no target only talks: the callout shows and nothing is pointed at.
    public Target? Target { get; init; }

    // What the callout says when the target is not on screen, in place of Usher's own words for it.
    public string? IfMissing { get; init; }

    public Placement Placement { get; init; }

    public Advance Advance { get; init; } = new();
}

internal sealed record Target
{
    public TargetKind Kind { get; init; }

    // The name the window is made with, "###" part and all.
    public string Window { get; init; } = string.Empty;

    // The name a child window is begun with, when the target is inside one.
    public string? Child { get; init; }

    public WindowPart Part { get; init; }

    public string? Bar { get; init; }

    public string? Tab { get; init; }

    // The IDs pushed between the window and the target, outermost first. For an item the last one is its own label.
    public IReadOnlyList<string> Path { get; init; } = [];

    // An item's ID as the inspector shows it, for when the path can't be worked out.
    public string? Id { get; init; }

    public Region? Region { get; init; }

    // The name the host plugin gave a control by calling Mark after drawing it.
    public string? Mark { get; init; }

    // Looked for when this target can't be found: the same thing where another layout of the plugin puts it.
    public Target? Or { get; init; }

    // Said in the callout when this is the one that was found: what to do here to get to the real thing.
    public string? Note { get; init; }
}

// Sizes and offsets are in pixels at 100% scale.
internal sealed record Region
{
    public Anchor Anchor { get; init; }

    public float X { get; init; }

    public float Y { get; init; }

    public float Width { get; init; }

    public float Height { get; init; }
}

internal sealed record Advance
{
    public AdvanceOn On { get; init; }

    // The window to watch. Left out, it is the target's window.
    public string? Window { get; init; }
}
