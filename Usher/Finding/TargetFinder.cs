using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility;
using Usher.Layout;
using Usher.Tutorials;

namespace Usher.Finding;

internal sealed class TargetFinder
{
    private readonly ItemFinder items = new();

    public Sighting Find(Target target)
    {
        var window = WindowFinder.Named(target.Window);
        var title = WindowFinder.TitleOf(target.Window);
        if (!WindowFinder.IsShown(window))
        {
            return Sighting.Lacking($"Usher can't see the \"{title}\" window. Open it to carry on.");
        }

        var wantsTheInside = target.Kind != TargetKind.Window || target.Child is not null;
        if (window.Collapsed && wantsTheInside)
        {
            return Sighting.Lacking($"The \"{title}\" window is folded up. Double-click its title bar to unfold it.");
        }

        var within = target.Child is { } child ? WindowFinder.ChildOf(window, child) : window;
        if (!WindowFinder.IsShown(within))
        {
            return Sighting.Lacking($"Usher can't see that part of the \"{title}\" window just now.");
        }

        return target.Kind switch
        {
            TargetKind.Tab => TabFinder.Find(target, within),
            TargetKind.Item => items.Find(target, within),
            TargetKind.Region when target.Region is { } region =>
                Sighting.At(RegionMaths.Place(WindowFinder.BoxOf(within), region, ImGuiHelpers.GlobalScale), Certainty.Hint),
            _ => Sighting.At(target.Part == WindowPart.TitleBar ? WindowFinder.TitleBarOf(within) : WindowFinder.BoxOf(within)),
        };
    }

    public static bool IsShown(string window) => WindowFinder.IsShown(WindowFinder.Named(window));
}
