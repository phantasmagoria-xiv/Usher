using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility;
using Usher.Finding;
using Usher.Layout;

namespace Usher.Ui;

// Drawn on the foreground list, which is above every window and takes no input: the player can still click whatever
// is under the shade, the target most of all.
internal sealed class Overlay(Runner runner, CalloutCard card)
{
    private const float RoomRoundTheTarget = 5f;
    private const float ArrowLength = 14f;
    private const float ArrowTravel = 7f;

    public void Draw()
    {
        if (runner.Running is not { } running)
        {
            return;
        }

        var viewport = ImGuiHelpers.MainViewport;
        var screen = Box.At(viewport.Pos, viewport.Size);
        var sighting = runner.Sighting;
        var placed = card.Draw(running, sighting, screen);
        if (sighting.Box is not { } target)
        {
            return;
        }

        var scale = ImGuiHelpers.GlobalScale;
        var canvas = ImGui.GetForegroundDrawList(viewport);
        var lit = target.Grown(RoomRoundTheTarget * scale).Within(screen);
        // A menu or a list the player has opened would be shaded with everything else, so the shade waits until it closes.
        if (!ImGui.IsPopupOpen(string.Empty, ImGuiPopupFlags.AnyPopupId | ImGuiPopupFlags.AnyPopupLevel))
        {
            foreach (var shade in Dimming.Around(screen, lit, card.Box))
            {
                canvas.AddRectFilled(shade.Min, shade.Max, Ink.Packed(Ink.Shade));
            }
        }

        // A place that is not exact is drawn paler, so it doesn't claim more than is known.
        var pulse = 0.5f + (0.5f * MathF.Sin((float)ImGui.GetTime() * 4f));
        var colour = sighting.Certainty == Certainty.Exact ? Ink.Accent : Ink.Soft;
        canvas.AddRect(lit.Min, lit.Max, Ink.Packed(colour, 0.55f + (0.45f * pulse)), 6f * scale, ImDrawFlags.None, (2f + pulse) * scale);
        if (Arrow.Towards(lit, placed.Side, ArrowLength * scale, (3f + (ArrowTravel * pulse)) * scale) is { } arrow)
        {
            canvas.AddTriangleFilled(arrow.Tip, arrow.Left, arrow.Right, Ink.Packed(colour));
        }
    }
}
