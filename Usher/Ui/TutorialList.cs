using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility.Raii;
using Usher.Storage;
using Usher.Tutorials;

namespace Usher.Ui;

// A ready-made list for a host to draw inside a window of its own.
internal sealed class TutorialList(TutorialLibrary library, ProgressStore progress, Runner runner, Inspector inspector)
{
    public void Draw()
    {
        using var id = ImRaii.PushId("usher-list");
        var catalogue = library.Catalogue;
        if (runner.Running is { } running)
        {
            if (ImGui.Button("Stop"))
            {
                runner.Stop();
            }

            ImGui.SameLine();
            ImGui.TextColored(Ink.Accent, $"Showing {running.Tutorial.Title}, step {running.Index + 1} of {running.Count}");
            ImGui.Separator();
        }

        if (catalogue.Tutorials.Count == 0)
        {
            ImGui.TextColored(Ink.Muted, "No tutorials found.");
        }

        // One plugin's tutorials need no heading to say whose they are.
        var plugins = catalogue.Tutorials.GroupBy(tutorial => tutorial.Plugin, StringComparer.OrdinalIgnoreCase).ToArray();
        foreach (var plugin in plugins)
        {
            if (plugins.Length > 1 && !ImGui.CollapsingHeader(plugin.Key, ImGuiTreeNodeFlags.DefaultOpen))
            {
                continue;
            }

            foreach (var tutorial in plugin)
            {
                DrawOne(tutorial);
            }
        }

        ImGui.Spacing();
        if (ImGui.CollapsingHeader(catalogue.Problems.Count > 0 ? $"For tutorial writers ({catalogue.Problems.Count} to fix)###writers" : "For tutorial writers###writers"))
        {
            DrawForWriters(catalogue);
        }
    }

    private void DrawForWriters(Catalogue catalogue)
    {
        if (ImGui.Button("Reload the files"))
        {
            library.Reload();
        }

        ImGui.SameLine();
        var inspecting = inspector.IsOn;
        if (ImGui.Checkbox("Inspect", ref inspecting))
        {
            inspector.IsOn = inspecting;
        }

        if (ImGui.IsItemHovered())
        {
            ImGui.SetTooltip("Shows the window, tab, mark and item ID under the mouse.");
        }

        foreach (var problem in catalogue.Problems)
        {
            ImGui.TextColored(Ink.Caution, problem.FileName);
            ImGui.TextWrapped(problem.Text);
        }
    }

    private void DrawOne(Tutorial tutorial)
    {
        using var id = ImRaii.PushId(tutorial.Id);
        var finished = progress.Current.HasFinished(tutorial.Id);
        var stop = progress.Current.StopOf(tutorial.Id);
        ImGui.AlignTextToFramePadding();
        ImGui.TextUnformatted(tutorial.Title);
        // The buttons keep to the right edge, so the titles line up whatever each one offers.
        var again = finished || stop is not null ? "Start again" : "Start";
        var resumes = stop is not null && !finished;
        var style = ImGui.GetStyle();
        var width = Width(again) + (resumes ? Width("Continue") + style.ItemSpacing.X : 0f);
        var buttonsAt = ImGui.GetWindowContentRegionMax().X - width;

        // In a narrow window a long title leaves no room for how far along it is, and the buttons say enough.
        var state = finished ? "done" : stop is { } index ? $"stopped at step {index + 1} of {tutorial.Steps.Count}" : $"{tutorial.Steps.Count} steps";
        ImGui.SameLine();
        if (ImGui.GetCursorPosX() + ImGui.CalcTextSize(state).X + style.ItemSpacing.X <= buttonsAt)
        {
            ImGui.TextColored(finished ? Ink.Good : Ink.Muted, state);
            ImGui.SameLine();
        }

        ImGui.SetCursorPosX(MathF.Max(ImGui.GetCursorPosX(), buttonsAt));
        if (resumes)
        {
            if (ImGui.Button("Continue"))
            {
                runner.Start(tutorial.Id, whereLeft: true);
            }

            ImGui.SameLine();
        }

        if (ImGui.Button(again))
        {
            runner.Start(tutorial.Id);
        }

        if (!string.IsNullOrWhiteSpace(tutorial.Description))
        {
            using var colour = ImRaii.PushColor(ImGuiCol.Text, Ink.Muted);
            ImGui.TextWrapped(tutorial.Description);
        }

        ImGui.Spacing();

        float Width(string label) => ImGui.CalcTextSize(label).X + (style.FramePadding.X * 2f);
    }
}
