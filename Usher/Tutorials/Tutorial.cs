namespace Usher.Tutorials;

internal enum TargetKind
{
    Window,
    Tab,
    Item,
    Region,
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
}

// One tutorial file. The names here are the names in the file.
internal sealed record Tutorial
{
    public string Id { get; init; } = string.Empty;

    public string Title { get; init; } = string.Empty;

    public string Plugin { get; init; } = string.Empty;

    public string? Description { get; init; }

    public IReadOnlyList<Step> Steps { get; init; } = [];
}

internal sealed record Step
{
    public string Title { get; init; } = string.Empty;

    public string Body { get; init; } = string.Empty;

    // A step with no target only talks: the callout shows and nothing is pointed at.
    public Target? Target { get; init; }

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
