using Usher.Storage;

namespace Usher;

// The whole library from a plugin's side: make one, call Draw every frame, and start tutorials by id.
public sealed class TutorialGuide : IDisposable
{
    private readonly Action<string> log;
    private readonly TutorialLibrary library;
    private readonly Runner runner;

    public TutorialGuide(GuideOptions options)
    {
        log = options.Log ?? (_ => { });
        library = new TutorialLibrary(options.Folders, log);
        runner = new Runner(library);
        library.Reload();
    }

    public IReadOnlyList<TutorialInfo> Available =>
        [.. library.Catalogue.Tutorials.Select(tutorial => new TutorialInfo(tutorial.Id, tutorial.Title, tutorial.Plugin, tutorial.Description, tutorial.Steps.Count))];

    public IReadOnlyList<TutorialProblem> Problems => library.Catalogue.Problems;

    public bool IsRunning => runner.Running is not null;

    // False when there is no tutorial with that id.
    public bool Start(string id) => runner.Start(id);

    public void Stop() => runner.Stop();

    public void Reload() => library.Reload();

    public void Dispose() => runner.Stop();
}
