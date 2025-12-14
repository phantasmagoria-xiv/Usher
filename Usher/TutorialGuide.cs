using Usher.Storage;

namespace Usher;

// The whole library from a plugin's side: make one, call Draw every frame, and start tutorials by id.
public sealed class TutorialGuide
{
    private readonly Action<string> log;
    private readonly TutorialLibrary library;

    public TutorialGuide(GuideOptions options)
    {
        log = options.Log ?? (_ => { });
        library = new TutorialLibrary(options.Folders, log);
        library.Reload();
    }

    public IReadOnlyList<TutorialInfo> Available =>
        [.. library.Catalogue.Tutorials.Select(tutorial => new TutorialInfo(tutorial.Id, tutorial.Title, tutorial.Plugin, tutorial.Description, tutorial.Steps.Count))];

    public IReadOnlyList<TutorialProblem> Problems => library.Catalogue.Problems;

    public void Reload() => library.Reload();
}
