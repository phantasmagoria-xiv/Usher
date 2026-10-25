using Dalamud.Bindings.ImGui;
using Usher.Layout;
using Usher.Tutorials;

namespace Usher.Finding;

// ImGui forgets where a button was as soon as it has drawn it, so there is nowhere to read an item's rectangle from.
// The one item it does keep a rectangle for is the one with the focus, which is the last one clicked. So an item's ID
// is always known, and its place only once it has been clicked.
internal sealed class ItemFinder
{
    private readonly Dictionary<uint, Memory> remembered = [];

    public uint IdOf(Target target, ImGuiWindowPtr within) =>
        (target.Id is { } written ? ItemId.Read(written) : null) ?? Ids.Within(within.ID, target.Path);

    public Box? Find(uint id)
    {
        var context = ImGui.GetCurrentContext();
        if (context.NavId == id && WindowFinder.IsShown(context.NavWindow))
        {
            var window = context.NavWindow;
            var kept = window.NavRectRel[0];
            if (kept.Max.X > kept.Min.X && kept.Max.Y > kept.Min.Y)
            {
                remembered[id] = new(window.ID, new(kept.Min, kept.Max));
            }
        }

        return remembered.TryGetValue(id, out var memory) ? Placed(memory) : null;
    }

    // Kept from where the window's contents start, so it stays right when the window is moved or scrolled.
    private static Box? Placed(Memory memory)
    {
        var window = ImGuiP.FindWindowByID(memory.Window);
        if (!WindowFinder.IsShown(window))
        {
            return null;
        }

        var seen = memory.Box.MovedBy(window.DC.CursorStartPos).Within(new(window.InnerRect.Min, window.InnerRect.Max));
        return seen.IsEmpty ? null : seen;
    }

    private readonly record struct Memory(uint Window, Box Box);
}
