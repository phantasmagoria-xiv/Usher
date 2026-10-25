using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility;
using Usher.Layout;
using Usher.Tutorials;

namespace Usher.Finding;

internal sealed class TargetFinder(MarkBook marks)
{
    private readonly ItemFinder items = new();

    // A target that can't be found hands over to its "or", and the first one's reason is kept if none can.
    public Sighting Find(Target target)
    {
        var sighting = FindOne(target);
        if (sighting.Missing is null)
        {
            return sighting with { Note = target.Note };
        }

        return target.Or is { } other && Find(other) is { Missing: null } found ? found : sighting;
    }

    public static bool IsShown(string window) => WindowFinder.IsShown(WindowFinder.Named(window));

    private Sighting FindOne(Target target)
    {
        if (target.Kind == TargetKind.Mark && string.IsNullOrEmpty(target.Window))
        {
            return Marked(target, default, null);
        }

        var window = WindowFinder.Named(target.Window);
        if (!WindowFinder.IsShown(window))
        {
            // A window made with no title has nothing a player would know it by.
            return Sighting.Lacking(WindowFinder.TitleOf(target.Window) is { Length: > 0 } wanted && !target.Window.StartsWith('#')
                ? $"Usher can't see the \"{wanted}\" window. Open it to carry on."
                : "Usher can't see this on screen just now.");
        }

        var title = WindowFinder.TitleOf(WindowFinder.NameOf(window));
        var wantsTheInside = target.Kind != TargetKind.Window || target.Child is not null;
        if (window.Collapsed && wantsTheInside)
        {
            return Sighting.Lacking($"The \"{title}\" window is folded up. Double-click its title bar to unfold it.");
        }

        var within = target.Child is { } child ? WindowFinder.ChildOf(window, child) : window;
        if (!WindowFinder.IsShown(within))
        {
            return Sighting.Lacking($"That part of the \"{title}\" window isn't showing just now.");
        }

        var room = WindowFinder.BoxOf(window);
        var inside = WindowFinder.BoxOf(within);
        switch (target.Kind)
        {
            case TargetKind.Tab:
                return TabFinder.Find(target, within, room);
            case TargetKind.Item:
                var id = items.IdOf(target, within);
                return items.Find(id) is { } exact ? Sighting.At(exact, room, Certainty.Exact, id) : Roughly(target, inside, room, id);
            case TargetKind.Mark:
                return Marked(target, window, inside);
            case TargetKind.Region:
                return Roughly(target, inside, room, 0);
            default:
                return Sighting.At(target.Part == WindowPart.TitleBar ? WindowFinder.TitleBarOf(within) : inside, room);
        }
    }

    private Sighting Marked(Target target, ImGuiWindowPtr window, Box? inside)
    {
        var name = target.Mark ?? string.Empty;
        var mark = marks.Find(name, window.IsNull ? null : window.ID);
        Box? room = window.IsNull ? (mark is { } drawn && ImGuiP.FindWindowByID(drawn.Root) is { IsNull: false } home ? WindowFinder.BoxOf(home) : null) : WindowFinder.BoxOf(window);
        if (mark is { Seen.IsEmpty: false } seen)
        {
            return Sighting.At(seen.Seen, room, Certainty.Exact, seen.Id);
        }

        if (inside is not { } around)
        {
            return Sighting.Lacking($"Usher can't see \"{name}\" on screen just now.");
        }

        // Drawn but clipped away means it is there, further up or down the page.
        return mark is null ? Roughly(target, around, room, 0) : Sighting.Lacking($"\"{name}\" is out of view. Scroll to bring it back.");
    }

    // The best that can be said without knowing where the control is: the place the file suggests, or what it is in.
    private static Sighting Roughly(Target target, Box inside, Box? room, uint id) => target.Region is { } region
        ? Sighting.At(RegionMaths.Place(inside, region, ImGuiHelpers.GlobalScale), room, Certainty.Hint, id)
        : Sighting.At(inside, room, Certainty.Around, id);
}
