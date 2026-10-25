namespace Usher.Tutorials;

// The tutorials that can be run and what was wrong with the files that can't.
internal sealed record Catalogue(IReadOnlyList<Tutorial> Tutorials, IReadOnlyList<TutorialProblem> Problems)
{
    public static Catalogue Empty { get; } = new([], []);

    // Files come in the order they should win in: a later file takes the place of an earlier one with the same id, so
    // a file a player drops in can stand in for one that came with the plugin.
    public static Catalogue Of(IEnumerable<TutorialFile> files)
    {
        var kept = new Dictionary<string, TutorialFile>(StringComparer.OrdinalIgnoreCase);
        var problems = new List<TutorialProblem>();
        foreach (var file in files)
        {
            problems.AddRange(file.Problems.Select(problem => new TutorialProblem(file.FileName, problem)));
            if (file.Tutorial is not { } tutorial)
            {
                continue;
            }

            if (kept.TryGetValue(tutorial.Id, out var earlier))
            {
                problems.Add(new(file.FileName, $"It has the same id as {earlier.FileName}, \"{tutorial.Id}\", and is used in its place."));
            }

            kept[tutorial.Id] = file;
        }

        var tutorials = kept.Values
            .Select(file => file.Tutorial!)
            .OrderBy(tutorial => tutorial.Plugin, StringComparer.OrdinalIgnoreCase)
            .ThenBy(tutorial => tutorial.Order)
            .ThenBy(tutorial => tutorial.Title, StringComparer.OrdinalIgnoreCase)
            .ToArray();
        return new(tutorials, problems);
    }

    public Tutorial? Find(string id) => Tutorials.FirstOrDefault(tutorial => tutorial.Id.Equals(id, StringComparison.OrdinalIgnoreCase));
}
