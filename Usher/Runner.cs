using Usher.Finding;
using Usher.Storage;
using Usher.Tutorials;

namespace Usher;

// The tutorial being shown, if any: which step it is on, where that step's target is this frame, and when to move on.
internal sealed class Runner(TutorialLibrary library)
{
    private readonly TargetFinder finder = new();

    public Progression? Running { get; private set; }

    public Sighting Sighting { get; private set; }

    public bool Start(string id)
    {
        if (library.Catalogue.Find(id) is not { } tutorial)
        {
            return false;
        }

        Show(Progression.Begin(tutorial));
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
    }

    private void Show(Progression step)
    {
        Running = step;
        Sighting = Sighting.Nowhere;
    }
}
