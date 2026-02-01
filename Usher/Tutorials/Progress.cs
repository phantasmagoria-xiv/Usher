namespace Usher.Tutorials;

// Which tutorials the player has finished, and the step they were on in the ones they left part way.
internal sealed record Progress
{
    public IReadOnlyList<string> Finished { get; init; } = [];

    public IReadOnlyDictionary<string, int> StoppedAt { get; init; } = new Dictionary<string, int>();

    public bool HasFinished(string id) => Finished.Contains(id, StringComparer.OrdinalIgnoreCase);

    // Null when there is nothing to go back to: never started, finished, or left on the first step.
    public int? StopOf(string id) => StoppedAt.TryGetValue(id, out var index) && index > 0 ? index : null;

    public Progress Reaching(string id, int index) =>
        this with { StoppedAt = new Dictionary<string, int>(StoppedAt) { [id] = index } };

    public Progress Finishing(string id) => this with
    {
        Finished = HasFinished(id) ? Finished : [.. Finished, id],
        StoppedAt = StoppedAt.Where(stop => stop.Key != id).ToDictionary(),
    };
}
