using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility;
using Usher.Layout;
using Usher.Tutorials;

namespace Usher.Finding;

// ImGui forgets where a button was as soon as it has drawn it, so there is nowhere to read an item's rectangle from.
// What it does keep is which ID the mouse is over, which is held down, and which has the keyboard focus. This watches
// those for the wanted ID and remembers what they give away about where the item is.
internal sealed class ItemFinder
{
    private const float RoomRoundThePointer = 10f;

    private readonly Dictionary<uint, Memory> remembered = [];

    public Sighting Find(Target target, ImGuiWindowPtr within)
    {
        var id = (target.Id is { } written ? ItemId.Read(written) : null) ?? Ids.Within(within.ID, target.Path);
        Watch(id);
        if (remembered.TryGetValue(id, out var memory) && Placed(memory) is { } box)
        {
            return Sighting.At(box, memory.IsExact ? Certainty.Exact : Certainty.Learned, id);
        }

        var room = WindowFinder.BoxOf(within);
        return Sighting.At(target.Region is { } hint ? RegionMaths.Place(room, hint, ImGuiHelpers.GlobalScale) : room, Certainty.Hint, id);
    }

    private void Watch(uint id)
    {
        var context = ImGui.GetCurrentContext();
        var mouse = ImGui.GetMousePos();

        // The item with the focus has its rectangle kept on its window, and ImGui keeps that up to date every frame.
        // A click gives an item the focus, so this is known from the first click on.
        if (context.NavId == id && WindowFinder.IsShown(context.NavWindow))
        {
            var window = context.NavWindow;
            var kept = window.NavRectRel[0];
            if (kept.Max.X > kept.Min.X && kept.Max.Y > kept.Min.Y)
            {
                remembered[id] = new(window.ID, new(kept.Min, kept.Max), true);
                return;
            }
        }

        if (remembered.TryGetValue(id, out var memory) && memory.IsExact)
        {
            return;
        }

        // While the mouse is over the item, every place the mouse has been is inside it.
        if (context.HoveredId == id && WindowFinder.IsShown(context.HoveredWindow))
        {
            var window = context.HoveredWindow;
            var point = mouse - window.DC.CursorStartPos;
            remembered[id] = memory is { } known && known.Window == window.ID
                ? known with { Box = known.Box.Including(point) }
                : new(window.ID, new(point, point), false);
        }

        // As a press begins ImGui notes how far into the item the mouse was, which gives away its top left corner.
        if (context.ActiveId == id && context.ActiveIdIsJustActivated && remembered.TryGetValue(id, out var pressed))
        {
            var window = context.ActiveIdWindow;
            if (!window.IsNull && window.ID == pressed.Window)
            {
                var corner = mouse - context.ActiveIdClickOffset - window.DC.CursorStartPos;
                remembered[id] = pressed with { Box = new(corner, Vector2.Max(pressed.Box.Max, corner)) };
            }
        }
    }

    // Kept from where the window's contents start, so it stays right when the window is moved or scrolled.
    private static Box? Placed(Memory memory)
    {
        var window = ImGuiP.FindWindowByID(memory.Window);
        if (!WindowFinder.IsShown(window))
        {
            return null;
        }

        var box = memory.Box.MovedBy(window.DC.CursorStartPos);
        box = memory.IsExact ? box : box.Grown(RoomRoundThePointer * ImGuiHelpers.GlobalScale);
        var seen = box.Within(new(window.InnerRect.Min, window.InnerRect.Max));
        return seen.IsEmpty ? null : seen;
    }

    private readonly record struct Memory(uint Window, Box Box, bool IsExact);
}
