using System.Numerics;
using System.Runtime.InteropServices;
using Dalamud.Bindings.ImGui;
using Usher.Layout;
using Usher.Tutorials;

namespace Usher.Finding;

// ImGui keeps every tab bar, and each tab's offset and width in it, from one frame to the next. That makes a tab the
// one kind of control whose rectangle can be read exactly without the other plugin's help.
internal static unsafe class TabFinder
{
    public static Sighting Find(Target target, ImGuiWindowPtr within, Box room)
    {
        var label = target.Tab ?? string.Empty;
        uint? wanted = target.Bar is { } bar ? Ids.Within(within.ID, [.. target.Path, bar]) : null;
        var inside = WindowFinder.BoxOf(within);
        foreach (var shown in ShownBars())
        {
            // Without the bar's ID, any bar drawn inside the window will do, as long as it has a tab with the label.
            var tabBar = (ImGuiTabBar*)shown;
            if (wanted is { } id ? tabBar->ID != id : !inside.Contains(BoxOf(tabBar).Centre))
            {
                continue;
            }

            var tab = TabNamed(tabBar, label);
            if (tab == null)
            {
                continue;
            }

            // A crowded bar scrolls, and a tab scrolled out of it has nothing left to point at.
            var box = BoxOf(tabBar, tab);
            return box.IsEmpty
                ? Sighting.Lacking($"The \"{WindowFinder.TitleOf(label)}\" tab has scrolled out of view. Scroll the tabs to bring it back.")
                : Sighting.At(box, room, Certainty.Exact, tab->ID, tabBar->SelectedTabId == tab->ID);
        }

        return Sighting.Lacking($"Usher can't see a tab called \"{WindowFinder.TitleOf(label)}\" in that window just now.");
    }

    // For the inspector: the label of the tab the point is on.
    public static string? TabAt(Vector2 point)
    {
        foreach (var shown in ShownBars())
        {
            var tabBar = (ImGuiTabBar*)shown;
            var tabs = tabBar->Tabs;
            for (var index = 0; index < tabs.Size; index++)
            {
                var tab = tabs.Data + index;
                if (IsShown(tab) && BoxOf(tabBar, tab).Contains(point))
                {
                    return NameOf(tabBar, tab);
                }
            }
        }

        return null;
    }

    // The pool's map says which slots are in use; a slot that was given back holds rubbish.
    private static List<nint> ShownBars()
    {
        var context = ImGui.GetCurrentContext();
        var frame = context.FrameCount;
        ref var pool = ref context.TabBars;
        var slots = pool.Map.Data;
        var shown = new List<nint>();
        for (var index = 0; index < slots.Size; index++)
        {
            var slot = slots[index].Union.ValI;
            if (slot < 0 || slot >= pool.Buf.Size)
            {
                continue;
            }

            var tabBar = pool.Buf.Data + slot;
            if (tabBar->CurrFrameVisible >= frame - 1)
            {
                shown.Add((nint)tabBar);
            }
        }

        return shown;
    }

    private static bool IsShown(ImGuiTabItem* tab) => tab->LastFrameVisible >= ImGui.GetCurrentContext().FrameCount - 1;

    private static ImGuiTabItem* TabNamed(ImGuiTabBar* tabBar, string label)
    {
        var tabs = tabBar->Tabs;
        for (var index = 0; index < tabs.Size; index++)
        {
            var tab = tabs.Data + index;
            var name = NameOf(tabBar, tab);
            if (IsShown(tab) && (name == label || WindowFinder.TitleOf(name) == label))
            {
                return tab;
            }
        }

        return null;
    }

    private static string NameOf(ImGuiTabBar* tabBar, ImGuiTabItem* tab)
    {
        var names = tabBar->TabsNames.Buf;
        return tab->NameOffset >= 0 && tab->NameOffset < names.Size
            ? Marshal.PtrToStringUTF8((nint)(names.Data + tab->NameOffset)) ?? string.Empty
            : string.Empty;
    }

    private static Box BoxOf(ImGuiTabBar* tabBar) => new(tabBar->BarRect.Min, tabBar->BarRect.Max);

    // The same sum ImGui does when it lays the tab out, cut off where the bar ends.
    private static Box BoxOf(ImGuiTabBar* tabBar, ImGuiTabItem* tab)
    {
        var bar = BoxOf(tabBar);
        var left = bar.Min.X + MathF.Floor(tab->Offset - tabBar->ScrollingAnim);
        return new Box(new(left, bar.Min.Y), new(left + tab->Width, bar.Max.Y)).Within(bar);
    }
}
