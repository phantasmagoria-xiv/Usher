using Dalamud.Bindings.ImGui;
using Usher.Layout;

namespace Usher.Finding;

// Where the host plugin's marked controls were drawn. A plugin that calls Mark after a control tells Usher exactly
// where that control is, which nothing read from outside can.
internal sealed unsafe class MarkBook
{
    private readonly Dictionary<string, List<Marked>> marks = new(StringComparer.Ordinal);

    // Nothing is written down unless something is going to read it, so a mark costs a plugin next to nothing.
    public bool IsWatching
    {
        get;
        set
        {
            if (!value)
            {
                marks.Clear();
            }

            field = value;
        }
    }

    public void Note(string name)
    {
        if (!IsWatching)
        {
            return;
        }

        var frame = ImGui.GetFrameCount();
        var window = ImGuiP.GetCurrentWindowRead();
        if (window.IsNull)
        {
            return;
        }

        if (!marks.TryGetValue(name, out var seen))
        {
            marks[name] = seen = [];
        }

        // The same name can be drawn in more than one window in a frame. Older frames are of no use.
        seen.RemoveAll(mark => mark.Frame != frame);
        var clip = window.Handle->ClipRect;
        var box = new Box(ImGui.GetItemRectMin(), ImGui.GetItemRectMax());
        seen.Add(new(frame, window.RootWindow.IsNull ? window.ID : window.RootWindow.ID, ImGuiP.GetItemID(), box, box.Within(new(clip.Min, clip.Max))));
    }

    // The mark as it was last drawn, in the given window when one is asked for. Usher may draw before or after the
    // plugin's windows, so last frame's marks are as good as this frame's.
    public Marked? Find(string name, uint? root)
    {
        if (!marks.TryGetValue(name, out var seen))
        {
            return null;
        }

        var frame = ImGui.GetFrameCount();
        foreach (var mark in seen)
        {
            if (mark.Frame >= frame - 1 && (root is null || mark.Root == root))
            {
                return mark;
            }
        }

        return null;
    }

    // For the inspector: the names of the marks the point is on.
    public IEnumerable<string> At(System.Numerics.Vector2 point)
    {
        var frame = ImGui.GetFrameCount();
        return marks.Where(each => each.Value.Any(mark => mark.Frame >= frame - 1 && mark.Seen.Contains(point))).Select(each => each.Key);
    }

    // Seen is the part of the control that is not scrolled or clipped out of view.
    internal readonly record struct Marked(int Frame, uint Root, uint Id, Box Whole, Box Seen);
}
