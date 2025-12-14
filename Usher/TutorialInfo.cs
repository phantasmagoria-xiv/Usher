namespace Usher;

// What a host needs to offer a tutorial: its id to start it by, and the words to show for it.
public sealed record TutorialInfo(string Id, string Title, string Plugin, string? Description, int Steps);
