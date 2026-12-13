using System.Numerics;
using Dalamud.Bindings.ImGui;

namespace Twinless.Windows;

/// <summary>
/// Paleta tirada da arte do plugin: azul da bandeira, creme do tecido, vermelho da capa,
/// dourado das fivelas e ciano do cristal.
/// </summary>
internal static class Theme
{
    public static readonly Vector4 Cream = new(0.93f, 0.87f, 0.70f, 1.0f);
    public static readonly Vector4 Crystal = new(0.45f, 0.80f, 0.93f, 1.0f);
    public static readonly Vector4 Warn = new(1.0f, 0.45f, 0.40f, 1.0f);

    private static readonly Vector4 Navy = new(0.15f, 0.22f, 0.40f, 1.0f);
    private static readonly Vector4 NavyHover = new(0.21f, 0.31f, 0.55f, 1.0f);
    private static readonly Vector4 NavyActive = new(0.26f, 0.38f, 0.65f, 1.0f);
    private static readonly Vector4 Gold = new(0.80f, 0.62f, 0.28f, 1.0f);

    private static readonly (ImGuiCol Slot, Vector4 Color)[] Colors =
    {
        (ImGuiCol.TitleBg, Navy),
        (ImGuiCol.TitleBgActive, NavyHover),
        (ImGuiCol.Button, Navy),
        (ImGuiCol.ButtonHovered, NavyHover),
        (ImGuiCol.ButtonActive, NavyActive),
        (ImGuiCol.Header, Navy),
        (ImGuiCol.HeaderHovered, NavyHover),
        (ImGuiCol.HeaderActive, NavyActive),
        (ImGuiCol.TableHeaderBg, Navy),
        (ImGuiCol.CheckMark, Gold),
        (ImGuiCol.Separator, Gold),
    };

    /// <summary>Empilha as cores; chame <see cref="Pop"/> no mesmo quadro.</summary>
    public static void Push()
    {
        foreach (var (slot, color) in Colors) ImGui.PushStyleColor(slot, color);
    }

    public static void Pop() => ImGui.PopStyleColor(Colors.Length);
}
