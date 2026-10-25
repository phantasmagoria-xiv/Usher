using Usher.Finding;
using Usher.Storage;
using Usher.Ui;

namespace Usher;

// The whole library from a plugin's side: make one, call Draw every frame, and start tutorials by id.
public sealed class TutorialGuide : IDisposable
{
    private readonly Action<string> log;
    private readonly TutorialLibrary library;
    private readonly ProgressStore progress;
    private readonly MarkBook marks = new();
    private readonly Runner runner;
    private readonly Overlay overlay;
    private readonly Inspector inspector;
    private readonly TutorialList list;
    private string? fault;

    public TutorialGuide(GuideOptions options)
    {
        log = options.Log ?? (_ => { });
        library = new TutorialLibrary(options.Folders, log);
        progress = new ProgressStore(options.ProgressFile, log);
        runner = new Runner(library, progress, marks);
        overlay = new Overlay(runner, new CalloutCard(options.Name, runner));
        inspector = new Inspector(options.Name, runner, marks);
        list = new TutorialList(library, progress, runner, inspector);
        library.Reload();
    }

    public IReadOnlyList<TutorialInfo> Available =>
        [.. library.Catalogue.Tutorials.Select(tutorial => new TutorialInfo(tutorial.Id, tutorial.Title, tutorial.Plugin, tutorial.Description, tutorial.Steps.Count))];

    public IReadOnlyList<TutorialProblem> Problems => library.Catalogue.Problems;

    public bool IsRunning => runner.Running is not null;

    // Shows what is under the mouse, for writing tutorial files.
    public bool Inspecting
    {
        get => inspector.IsOn;
        set => inspector.IsOn = value;
    }

    // False when there is no tutorial with that id.
    public bool Start(string id)
    {
        // Marks are wanted from this frame on, not from the next time Draw comes round.
        marks.IsWatching = true;
        return runner.Start(id);
    }

    public void Stop() => runner.Stop();

    public void Reload() => library.Reload();

    // Optional. Called right after a control is drawn, it tells Usher exactly where that control is, and a tutorial
    // can then point at it by this name. It does nothing while no tutorial is showing.
    public void Mark(string name) => marks.Note(name);

    public bool IsFinished(string id) => progress.Current.HasFinished(id);

    // Once a frame, from the plugin's own UiBuilder.Draw. A fault here stops the tutorial instead of reaching Dalamud.
    public void Draw()
    {
        try
        {
            marks.IsWatching = IsRunning || Inspecting;
            runner.Look();
            overlay.Draw();
            inspector.Draw();
        }
        catch (Exception failure)
        {
            if (fault != failure.Message)
            {
                log($"Usher stopped the tutorial because it could not be drawn. {failure}");
            }

            fault = failure.Message;
            runner.Stop();
        }
    }

    // The tutorials with their Start buttons, to go inside a window the plugin has already begun.
    public void DrawList() => list.Draw();

    public void Dispose() => runner.Stop();
}
