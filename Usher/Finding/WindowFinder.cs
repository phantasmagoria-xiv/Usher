using System.Runtime.InteropServices;
using Dalamud.Bindings.ImGui;
using Usher.Layout;

namespace Usher.Finding;

internal static unsafe class WindowFinder
{
    // ImGui hashes only the part of a name from "###" on, and so does this, so the words before it can change freely.
    public static ImGuiWindowPtr Named(string name) => ImGuiP.FindWindowByName(name);

    // A window drawn later this frame is not active yet, but was last frame.
    public static bool IsShown(ImGuiWindowPtr window) => !window.IsNull && (window.Active || window.WasActive) && !window.Hidden;

    public static string NameOf(ImGuiWindowPtr window) =>
        window.IsNull ? string.Empty : Marshal.PtrToStringUTF8((nint)window.Name) ?? string.Empty;

    // The words in the title bar: the name without the part ImGui keeps for the ID.
    public static string TitleOf(string name)
    {
        var cut = name.IndexOf("##", StringComparison.Ordinal);
        return cut > 0 ? name[..cut] : name.TrimStart('#');
    }

    // ImGui names a child window after its parent: "parent/name_1A2B3C4D". The eight digits depend on the ID stack
    // where the child was begun, so the child is looked for by the name alone.
    public static ImGuiWindowPtr ChildOf(ImGuiWindowPtr window, string child)
    {
        var windows = ImGui.GetCurrentContext().Windows;
        ImGuiWindowPtr hidden = default;
        for (var index = 0; index < windows.Size; index++)
        {
            var candidate = windows[index];
            if (candidate.Handle == window.Handle || candidate.RootWindow.Handle != window.Handle || ChildNameOf(NameOf(candidate)) != child)
            {
                continue;
            }

            if (IsShown(candidate))
            {
                return candidate;
            }

            hidden = candidate;
        }

        return hidden;
    }

    // Null for a window that is not a child.
    public static string? ChildNameOf(string name)
    {
        var slash = name.LastIndexOf('/');
        var digits = name.LastIndexOf('_');
        return slash >= 0 && digits > slash && name.Length - digits == 9 ? name[(slash + 1)..digits] : null;
    }

    public static Box BoxOf(ImGuiWindowPtr window) => Box.At(window.Pos, window.Size);

    // The inner rectangle starts under the title bar, which is the only record of how tall the bar is.
    public static Box TitleBarOf(ImGuiWindowPtr window)
    {
        var whole = BoxOf(window);
        var hasNone = window.Collapsed || window.Flags.HasFlag(ImGuiWindowFlags.NoTitleBar) || window.Flags.HasFlag(ImGuiWindowFlags.MenuBar);
        return hasNone ? whole : new(whole.Min, new(whole.Max.X, window.InnerRect.Min.Y));
    }
}
