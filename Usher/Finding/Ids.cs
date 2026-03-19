using Dalamud.Bindings.ImGui;

namespace Usher.Finding;

internal static class Ids
{
    // ImGui makes an ID by hashing a label with the ID above it on the stack as the seed, and a window's own ID is the
    // bottom of its stack. Doing the same along a path gives the ID the other plugin's control has.
    public static uint Within(uint seed, IEnumerable<string> path) => path.Aggregate(seed, (id, part) => ImGuiP.ImHashStr(part, id));
}
