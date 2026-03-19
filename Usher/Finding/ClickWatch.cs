using Dalamud.Bindings.ImGui;

namespace Usher.Finding;

// Tells when the player has clicked the target: pressed it and let go.
internal sealed class ClickWatch
{
    private bool isHeld;

    public void Forget() => isHeld = false;

    public bool Clicked(Sighting sighting)
    {
        // With an ID, ImGui itself says when the control is held, so a click next to it doesn't count.
        var holding = sighting.Id != 0
            ? ImGui.GetCurrentContext().ActiveId == sighting.Id
            : sighting.Box is { } box && box.Contains(ImGui.GetMousePos()) && (isHeld ? ImGui.IsMouseDown(ImGuiMouseButton.Left) : ImGui.IsMouseClicked(ImGuiMouseButton.Left));
        var letGo = isHeld && !holding;
        isHeld = holding;
        return letGo;
    }
}
