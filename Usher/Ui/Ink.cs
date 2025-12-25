using System.Numerics;
using Dalamud.Bindings.ImGui;

namespace Usher.Ui;

internal static class Ink
{
    public static readonly Vector4 Accent = new(1f, 0.78f, 0.32f, 1f);
    public static readonly Vector4 Soft = new(0.85f, 0.87f, 0.92f, 1f);
    public static readonly Vector4 Muted = new(0.62f, 0.64f, 0.7f, 1f);
    public static readonly Vector4 Caution = new(1f, 0.6f, 0.35f, 1f);
    public static readonly Vector4 Good = new(0.45f, 0.85f, 0.55f, 1f);
    public static readonly Vector4 Shade = new(0f, 0f, 0f, 0.55f);
    public static readonly Vector4 Card = new(0.09f, 0.09f, 0.12f, 0.98f);

    public static uint Packed(Vector4 colour, float alpha = 1f) => ImGui.GetColorU32(colour with { W = colour.W * alpha });
}
