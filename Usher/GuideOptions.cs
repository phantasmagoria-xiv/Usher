namespace Usher;

public sealed class GuideOptions
{
    // Each plugin carries its own copy of the library. The name keeps one copy's callout apart from another's, so it
    // should be the plugin's own name.
    public required string Name { get; init; }

    // Every .json file in these folders is read as a tutorial. A later folder's file wins over an earlier one with the
    // same id.
    public IReadOnlyList<string> Folders { get; init; } = [];

    // Where finished tutorials and the step the player stopped on are kept. Left out, nothing is remembered.
    public string? ProgressFile { get; init; }

    // Told about files that can't be read and faults while drawing.
    public Action<string>? Log { get; init; }
}
