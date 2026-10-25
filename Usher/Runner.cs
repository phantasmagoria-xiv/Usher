using Usher.Finding;
using Usher.Storage;
using Usher.Tutorials;

namespace Usher;

// The tutorial being shown, if any: which step it is on, where that step's target is this frame, and when to move on.
internal sealed class Runner(TutorialLibrary library, ProgressStore progress, MarkBook marks)
{
    private readonly TargetFinder finder = new(marks);
    private readonly ClickWatch clicks = new();
    private Signals? atStart;

    public Progression? Running { get; private set; }

    public Sighting Sighting { get; private set; }

    // True while the step will move on by itself once the player does what it asks.
    public bool Waits => Running is { } running && atStart is { } then && AdvanceRules.Waits(running.Step.Advance.On, then);

    // True when what the step waits for had been done before it began, so there is only Next to press.
    public bool IsDoneAlready => Running is { } running && atStart is { } then && AdvanceRules.IsDoneAlready(running.Step.Advance.On, then);

    public bool Start(string id, bool whereLeft = false)
    {
        if (library.Catalogue.Find(id) is not { } tutorial)
        {
            return false;
        }

        Show(Progression.Begin(tutorial, whereLeft ? progress.Current.StopOf(tutorial.Id) ?? 0 : 0));
        return true;
    }

    public void Stop() => Running = null;

    public void Next()
    {
        if (Running is not { } running)
        {
            return;
        }

        if (running.Forward() is { } onwards)
        {
            Show(onwards);
        }
        else
        {
            progress.Keep(progress.Current.Finishing(running.Tutorial.Id));
            Stop();
        }
    }

    public void Back()
    {
        if (Running is { IsFirst: false } running)
        {
            Show(running.Back());
        }
    }

    // Once a frame, from the draw thread: this is the only part that reads ImGui.
    public void Look()
    {
        if (Running is not { } running)
        {
            return;
        }

        var step = running.Step;
        Sighting = step.Target is { } target ? finder.Find(target) : Sighting.Nowhere;
        var watched = step.Advance.Window ?? step.Target?.Window;
        var now = new Signals(watched is not null && TargetFinder.IsShown(watched), Sighting.IsSelected, clicks.Clicked(Sighting), Sighting is { Box: not null, Certainty: Certainty.Exact });
        atStart ??= now with { Clicked = false };
        if (AdvanceRules.ShouldAdvance(step.Advance.On, atStart.Value, now))
        {
            Next();
        }
    }

    private void Show(Progression step)
    {
        Running = step;
        Sighting = Sighting.Nowhere;
        atStart = null;
        clicks.Forget();
        progress.Keep(progress.Current.Reaching(step.Tutorial.Id, step.Index));
    }
}
