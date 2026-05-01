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
        if (ImGui.Button("Reload"))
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
            ImGui.SetTooltip("For writing tutorial files: shows the window, tab and item ID under the mouse.");
        }

        if (runner.Running is { } running)
        {
            ImGui.SameLine();
            if (ImGui.Button("Stop"))
            {
                runner.Stop();
            }

            ImGui.SameLine();
            ImGui.TextColored(Ink.Accent, $"Showing {running.Tutorial.Title}, step {running.Index + 1} of {running.Count}");
        }

        ImGui.Separator();
        var catalogue = library.Catalogue;
        if (catalogue.Tutorials.Count == 0)
        {
            ImGui.TextColored(Ink.Muted, "No tutorials found.");
        }

        foreach (var plugin in catalogue.Tutorials.GroupBy(tutorial => tutorial.Plugin, StringComparer.OrdinalIgnoreCase))
        {
            if (!ImGui.CollapsingHeader(plugin.Key, ImGuiTreeNodeFlags.DefaultOpen))
            {
                continue;
            }

            foreach (var tutorial in plugin)
            {
                DrawOne(tutorial);
            }
        }

        if (catalogue.Problems.Count > 0 && ImGui.CollapsingHeader($"Files with problems ({catalogue.Problems.Count})###problems", ImGuiTreeNodeFlags.DefaultOpen))
        {
            foreach (var problem in catalogue.Problems)
            {
                ImGui.TextColored(Ink.Caution, problem.FileName);
                ImGui.SameLine();
                ImGui.TextWrapped(problem.Text);
            }
        }
    }

    private void DrawOne(Tutorial tutorial)
    {
        using var id = ImRaii.PushId(tutorial.Id);
        var finished = progress.Current.HasFinished(tutorial.Id);
        var stop = progress.Current.StopOf(tutorial.Id);
        if (stop is not null && !finished)
        {
            if (ImGui.Button("Continue"))
            {
                runner.Start(tutorial.Id, whereLeft: true);
            }

            ImGui.SameLine();
        }

        if (ImGui.Button(finished || stop is not null ? "Restart" : "Start"))
        {
            runner.Start(tutorial.Id);
        }

        ImGui.SameLine();
        ImGui.TextUnformatted(tutorial.Title);
        ImGui.SameLine();
        ImGui.TextColored(
            finished ? Ink.Good : Ink.Muted,
            finished ? "finished" : stop is { } index ? $"stopped at step {index + 1} of {tutorial.Steps.Count}" : $"{tutorial.Steps.Count} steps");
        if (!string.IsNullOrWhiteSpace(tutorial.Description))
        {
            using var colour = ImRaii.PushColor(ImGuiCol.Text, Ink.Muted);
            ImGui.TextWrapped(tutorial.Description);
        }
    }
}
