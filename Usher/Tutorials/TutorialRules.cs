namespace Usher.Tutorials;

internal static class TutorialRules
{
    // Every rule the tutorial breaks, in words for whoever wrote the file. None means it can be run.
    public static IReadOnlyList<string> BrokenBy(Tutorial tutorial)
    {
        var problems = new List<string>();
        if (string.IsNullOrWhiteSpace(tutorial.Id))
        {
            problems.Add("It needs an \"id\".");
        }
        else if (tutorial.Id.Any(char.IsWhiteSpace))
        {
            problems.Add("Its \"id\" can't have spaces in it.");
        }

        if (string.IsNullOrWhiteSpace(tutorial.Title))
        {
            problems.Add("It needs a \"title\".");
        }

        if (string.IsNullOrWhiteSpace(tutorial.Plugin))
        {
            problems.Add("It needs a \"plugin\": the name of the plugin it is for.");
        }

        if (tutorial.Steps is not { Count: > 0 })
        {
            problems.Add("It needs at least one step in \"steps\".");
            return problems;
        }

        for (var index = 0; index < tutorial.Steps.Count; index++)
        {
            var number = index + 1;
            problems.AddRange(BrokenBy(tutorial.Steps[index]).Select(problem => $"Step {number}: {problem}"));
        }

        return problems;
    }

    private static IEnumerable<string> BrokenBy(Step? step)
    {
        if (step is null)
        {
            yield return "it is empty.";
            yield break;
        }

        if (string.IsNullOrWhiteSpace(step.Title) && string.IsNullOrWhiteSpace(step.Body))
        {
            yield return "it needs a \"title\" or a \"body\".";
        }

        foreach (var problem in step.Target is { } target ? BrokenBy(target) : [])
        {
            yield return problem;
        }

        var advance = step.Advance ?? new Advance();
        var watched = advance.Window ?? step.Target?.Window;
        switch (advance.On)
        {
            case AdvanceOn.Click when step.Target is null:
                yield return "it advances on a click, so it needs a \"target\" to be clicked.";
                break;
            case AdvanceOn.Found when step.Target is null:
                yield return "it advances when its target is found, so it needs a \"target\".";
                break;
            case AdvanceOn.TabSelected when step.Target?.Kind != TargetKind.Tab:
                yield return "it advances when a tab is selected, so its target has to be a tab.";
                break;
            case AdvanceOn.WindowOpens or AdvanceOn.WindowCloses when string.IsNullOrWhiteSpace(watched):
                yield return "it advances when a window opens or closes, so it needs a \"window\" in \"advance\" or in its target.";
                break;
        }
    }

    private static IEnumerable<string> BrokenBy(Target target)
    {
        if (string.IsNullOrWhiteSpace(target.Window) && target.Kind != TargetKind.Mark)
        {
            yield return "its target needs a \"window\": the name the window is made with.";
        }

        switch (target.Kind)
        {
            case TargetKind.Tab when string.IsNullOrWhiteSpace(target.Tab):
                yield return "a tab target needs \"tab\": the label on the tab.";
                break;
            case TargetKind.Item when target.Path is not { Count: > 0 } && target.Id is null:
                yield return "an item target needs a \"path\" that ends in the item's label, or an \"id\" from the inspector.";
                break;
            case TargetKind.Item when target.Id is { } id && !ItemId.CanRead(id):
                yield return $"\"{id}\" isn't an item ID. It should look like 0x1A2B3C4D.";
                break;
            case TargetKind.Region when target.Region is null:
                yield return "a region target needs a \"region\".";
                break;
            case TargetKind.Mark when string.IsNullOrWhiteSpace(target.Mark):
                yield return "a mark target needs \"mark\": the name the plugin marks the control with.";
                break;
        }

        if (target.Region is { Width: <= 0f } or { Height: <= 0f })
        {
            yield return "its region needs a \"width\" and a \"height\" above zero.";
        }

        foreach (var problem in target.Or is { } other ? BrokenBy(other) : [])
        {
            yield return problem;
        }
    }
}
