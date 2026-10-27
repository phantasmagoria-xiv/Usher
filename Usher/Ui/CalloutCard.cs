using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Utility.Raii;
using Usher.Finding;
using Usher.Layout;
using Usher.Tutorials;

namespace Usher.Ui;

// The card that says what the step is about. It is a window of its own so its buttons are real buttons.
internal sealed class CalloutCard(string name, Runner runner)
{
    private const float TextWidth = 340f;
    private const float Gap = 30f;
    private const ImGuiWindowFlags Flags = ImGuiWindowFlags.NoTitleBar | ImGuiWindowFlags.NoResize | ImGuiWindowFlags.NoMove
        | ImGuiWindowFlags.NoCollapse | ImGuiWindowFlags.NoSavedSettings | ImGuiWindowFlags.AlwaysAutoResize
        | ImGuiWindowFlags.NoFocusOnAppearing | ImGuiWindowFlags.NoNav | ImGuiWindowFlags.NoDocking;

    // The size is only known once it has been drawn, so the first frame is placed by a guess.
    private Vector2 size = new(TextWidth + 30f, 150f);

    public Box Box { get; private set; }

    public Placed Draw(Progression running, Sighting sighting, Box screen)
    {
        var scale = ImGuiHelpers.GlobalScale;
        var placed = CalloutPlacement.Place(sighting.Box, sighting.Room, size, screen, running.Step.Placement, Gap * scale);
        ImGui.SetNextWindowPos(placed.Corner);
        using var rounding = ImRaii.PushStyle(ImGuiStyleVar.WindowRounding, 8f * scale);
        using var padding = ImRaii.PushStyle(ImGuiStyleVar.WindowPadding, new Vector2(14f, 12f) * scale);
        using var fill = ImRaii.PushColor(ImGuiCol.WindowBg, Ink.Card);
        using var border = ImRaii.PushColor(ImGuiCol.Border, Ink.Accent);
        if (ImGui.Begin($"###usher-callout-{name}", Flags))
        {
            // Nothing else keeps it above the window it is talking about. A menu or a list the player has open is left on top.
            if (!ImGui.IsPopupOpen(string.Empty, ImGuiPopupFlags.AnyPopupId | ImGuiPopupFlags.AnyPopupLevel))
            {
                ImGuiP.BringWindowToDisplayFront(ImGuiP.GetCurrentWindow());
            }

            DrawContents(running, sighting, scale);
            size = ImGui.GetWindowSize();
            Box = Box.At(ImGui.GetWindowPos(), size);
        }

        ImGui.End();
        return placed;
    }

    private void DrawContents(Progression running, Sighting sighting, float scale)
    {
        var step = running.Step;
        ImGui.Dummy(new Vector2(TextWidth * scale, 0f));
        ImGui.PushTextWrapPos(ImGui.GetCursorPosX() + (TextWidth * scale));
        if (step.Title.Length > 0)
        {
            ImGui.TextColored(Ink.Accent, step.Title);
        }

        if (step.Body.Length > 0)
        {
            ImGui.TextUnformatted(step.Body);
        }

        // Not on screen: the file's own words for that if it has any, and Usher's only when nothing can be lit at all.
        var isThere = sighting.Missing is null && (sighting.Certainty != Certainty.Around || step.Target is null or { Kind: TargetKind.Window });
        if (!isThere && (step.IfMissing ?? sighting.Missing) is { } missing)
        {
            ImGui.Spacing();
            ImGui.TextColored(Ink.Caution, missing);
        }
        else if (isThere && sighting.Note is { } note)
        {
            ImGui.Spacing();
            ImGui.TextColored(Ink.Caution, note);
        }

        if (runner.Waits)
        {
            ImGui.Spacing();
            ImGui.TextColored(Ink.Muted, "This step moves on by itself once you've done it.");
        }
        else if (runner.IsDoneAlready)
        {
            ImGui.Spacing();
            ImGui.TextColored(Ink.Good, "That's done already. Press Next.");
        }

        ImGui.PopTextWrapPos();
        ImGui.Spacing();
        ImGui.Separator();
        ImGui.AlignTextToFramePadding();
        ImGui.TextColored(Ink.Muted, $"Step {running.Index + 1} of {running.Count}");
        DrawButtons(running, scale);
    }

    private void DrawButtons(Progression running, float scale)
    {
        var next = running.IsLast ? "Done" : runner.Waits ? "Skip" : "Next";
        var style = ImGui.GetStyle();
        var width = Width("Back") + Width(next) + Width("Stop") + (style.ItemSpacing.X * 2f);
        ImGui.SameLine(MathF.Max(ImGui.GetCursorPosX(), style.WindowPadding.X + (TextWidth * scale) - width));
        using (ImRaii.Disabled(running.IsFirst))
        {
            if (ImGui.Button("Back"))
            {
                runner.Back();
            }
        }

        ImGui.SameLine();
        if (ImGui.Button(next))
        {
            runner.Next();
        }

        ImGui.SameLine();
        if (ImGui.Button("Stop"))
        {
            runner.Stop();
        }

        float Width(string label) => ImGui.CalcTextSize(label).X + (style.FramePadding.X * 2f);
    }
}
