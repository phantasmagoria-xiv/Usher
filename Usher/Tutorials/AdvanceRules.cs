namespace Usher.Tutorials;

// What a step can wait for, as it stands this frame.
internal readonly record struct Signals(bool WindowShown, bool TabSelected, bool Clicked, bool Found);

internal static class AdvanceRules
{
    public static bool IsMet(AdvanceOn on, Signals signals) => on switch
    {
        AdvanceOn.Click => signals.Clicked,
        AdvanceOn.WindowOpens => signals.WindowShown,
        AdvanceOn.WindowCloses => !signals.WindowShown,
        AdvanceOn.TabSelected => signals.TabSelected,
        AdvanceOn.Found => signals.Found,
        _ => false,
    };

    // A step moves on when the player does what it asks. If that was already so when the step began, there is nothing
    // to wait for, and moving on at once would skip the step unread, so it waits for Next like any other.
    public static bool Waits(AdvanceOn on, Signals atStart) => on != AdvanceOn.Next && !IsMet(on, atStart);

    // What the step asks for had been done before the step began.
    public static bool IsDoneAlready(AdvanceOn on, Signals atStart) => on != AdvanceOn.Next && IsMet(on, atStart);

    public static bool ShouldAdvance(AdvanceOn on, Signals atStart, Signals now) => Waits(on, atStart) && IsMet(on, now);
}
