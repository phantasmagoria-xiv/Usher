using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility;
using Usher.Finding;
using Usher.Tutorials;

namespace Usher.Ui;

// For whoever writes a tutorial file: what the mouse is over, in the words a target is written in.
internal sealed class Inspector(string name, Runner runner, MarkBook marks)
{
    private const ImGuiWindowFlags Flags = ImGuiWindowFlags.NoTitleBar | ImGuiWindowFlags.NoResize | ImGuiWindowFlags.NoMove
        | ImGuiWindowFlags.NoSavedSettings | ImGuiWindowFlags.AlwaysAutoResize | ImGuiWindowFlags.NoFocusOnAppearing
        | ImGuiWindowFlags.NoNav | ImGuiWindowFlags.NoInputs | ImGuiWindowFlags.NoDocking;

    public bool IsOn { get; set; }

    public void Draw()
    {
        var context = ImGui.GetCurrentContext();
        var hovered = context.HoveredWindow;
        if (!IsOn || hovered.IsNull)
        {
            return;
        }

        var scale = ImGuiHelpers.GlobalScale;
        var mouse = ImGui.GetMousePos();
        var box = WindowFinder.BoxOf(hovered);
        ImGui.GetForegroundDrawList(ImGuiHelpers.MainViewport).AddRect(box.Min, box.Max, Ink.Packed(Ink.Good), 0f, ImDrawFlags.None, 1f);
        ImGui.SetNextWindowPos(mouse + (new Vector2(18f, 18f) * scale));
        ImGui.SetNextWindowBgAlpha(0.92f);
        if (ImGui.Begin($"###usher-inspector-{name}", Flags))
        {
            ImGuiP.BringWindowToDisplayFront(ImGuiP.GetCurrentWindow());
            var root = hovered.RootWindow;
            Line("window", WindowFinder.NameOf(root.IsNull ? hovered : root));
            if (WindowFinder.ChildNameOf(WindowFinder.NameOf(hovered)) is { } child)
            {
                Line("child", child);
            }

            if (TabFinder.TabAt(mouse) is { } tab)
            {
                Line("tab", tab);
            }

            foreach (var mark in marks.At(mouse))
            {
                Line("mark", mark);
            }

            Line("item id", context.HoveredId == 0 ? "none" : ItemId.Write(context.HoveredId));
            var from = (mouse - box.Min) / scale;
            Line("from top left", $"x {from.X:0}, y {from.Y:0}");
            Line("size", $"{box.Size.X / scale:0} by {box.Size.Y / scale:0}");
            if (runner.Running is not null && runner.Sighting.Id != 0)
            {
                Line("this step wants", $"{ItemId.Write(runner.Sighting.Id)} ({runner.Sighting.Certainty})");
            }
        }

        ImGui.End();
    }

    private static void Line(string what, string value)
    {
        ImGui.TextColored(Ink.Muted, what);
        ImGui.SameLine();
        ImGui.TextUnformatted(value);
    }
}
