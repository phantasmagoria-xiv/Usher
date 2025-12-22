namespace Usher.Tutorials;

// Where the player is in a tutorial.
internal sealed record Progression(Tutorial Tutorial, int Index)
{
    public Step Step => Tutorial.Steps[Index];

    public int Count => Tutorial.Steps.Count;

    public bool IsFirst => Index == 0;

    public bool IsLast => Index == Count - 1;

    public static Progression Begin(Tutorial tutorial, int at = 0) => new(tutorial, Math.Clamp(at, 0, tutorial.Steps.Count - 1));

    // Null once the last step is done.
    public Progression? Forward() => IsLast ? null : this with { Index = Index + 1 };

    public Progression Back() => IsFirst ? this : this with { Index = Index - 1 };
}
