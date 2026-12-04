using System.Numerics;

using Dalamud.Bindings.ImGui;

namespace PeepingCat.UI;

internal static class Theme {
    internal static readonly Vector4 Accent = new(1.00f, 0.65f, 0.65f, 1f);
    internal static readonly Vector4 Primary = new(0.68f, 0.28f, 0.28f, 1f);
    internal static readonly Vector4 PrimaryHover = new(0.84f, 0.36f, 0.36f, 1f);
    internal static readonly Vector4 Muted = new(0.81f, 0.64f, 0.64f, 1f);
    internal static readonly Vector4 Dark = new(0.24f, 0.11f, 0.11f, 0.90f);
    internal static readonly Vector4 LogoBorder = new(0.97f, 0.46f, 0.46f, 0.90f);
    internal static readonly Vector4 LogoHover = new(0.50f, 0.20f, 0.20f, 0.80f);
    internal static readonly Vector4 LogoActive = new(0.40f, 0.13f, 0.13f, 1.00f);
    internal static readonly Vector4 Wrench = new(1.00f, 0.45f, 0.45f, 1.00f);
    internal static readonly Vector4 Icon = new(0.92f, 0.40f, 0.40f, 1f);

    private static readonly (ImGuiCol Col, Vector4 Color)[] Colours = {
        (ImGuiCol.Text, new Vector4(1.00f, 0.94f, 0.94f, 1f)),
        (ImGuiCol.TextDisabled, new Vector4(0.75f, 0.57f, 0.57f, 1f)),
        (ImGuiCol.WindowBg, new Vector4(0.12f, 0.06f, 0.06f, 1f)),
        (ImGuiCol.ChildBg, new Vector4(0.10f, 0.04f, 0.04f, 1f)),
        (ImGuiCol.PopupBg, new Vector4(0.16f, 0.07f, 0.07f, 0.98f)),
        (ImGuiCol.Border, new Vector4(0.72f, 0.33f, 0.33f, 0.70f)),
        (ImGuiCol.FrameBg, new Vector4(0.24f, 0.11f, 0.11f, 0.90f)),
        (ImGuiCol.FrameBgHovered, new Vector4(0.40f, 0.18f, 0.18f, 0.90f)),
        (ImGuiCol.FrameBgActive, new Vector4(0.48f, 0.22f, 0.22f, 0.95f)),
        (ImGuiCol.TitleBg, new Vector4(0.22f, 0.09f, 0.09f, 1f)),
        (ImGuiCol.TitleBgActive, new Vector4(0.44f, 0.17f, 0.17f, 1f)),
        (ImGuiCol.TitleBgCollapsed, new Vector4(0.18f, 0.08f, 0.08f, 1f)),
        (ImGuiCol.Button, new Vector4(0.68f, 0.28f, 0.28f, 0.85f)),
        (ImGuiCol.ButtonHovered, new Vector4(0.84f, 0.36f, 0.36f, 0.95f)),
        (ImGuiCol.ButtonActive, new Vector4(0.57f, 0.21f, 0.21f, 1f)),
        (ImGuiCol.Header, new Vector4(0.59f, 0.23f, 0.23f, 0.55f)),
        (ImGuiCol.HeaderHovered, new Vector4(0.77f, 0.33f, 0.33f, 0.75f)),
        (ImGuiCol.HeaderActive, new Vector4(0.66f, 0.26f, 0.26f, 0.95f)),
        (ImGuiCol.Separator, new Vector4(0.72f, 0.33f, 0.33f, 0.45f)),
        (ImGuiCol.CheckMark, new Vector4(1.00f, 0.66f, 0.66f, 1f)),
        (ImGuiCol.SliderGrab, new Vector4(0.88f, 0.39f, 0.39f, 1f)),
        (ImGuiCol.SliderGrabActive, new Vector4(1.00f, 0.50f, 0.50f, 1f)),
        (ImGuiCol.ScrollbarBg, new Vector4(0.12f, 0.06f, 0.06f, 0.90f)),
        (ImGuiCol.ScrollbarGrab, new Vector4(0.59f, 0.23f, 0.23f, 0.90f)),
        (ImGuiCol.ScrollbarGrabHovered, new Vector4(0.75f, 0.31f, 0.31f, 0.95f)),
        (ImGuiCol.ScrollbarGrabActive, new Vector4(0.86f, 0.37f, 0.37f, 1f)),
        (ImGuiCol.ResizeGrip, new Vector4(0.68f, 0.28f, 0.28f, 0.50f)),
        (ImGuiCol.ResizeGripHovered, new Vector4(0.84f, 0.36f, 0.36f, 0.80f)),
        (ImGuiCol.ResizeGripActive, new Vector4(0.95f, 0.44f, 0.44f, 1f))
    };

    internal static void Push() {
        foreach (var (col, color) in Colours) {
            ImGui.PushStyleColor(col, color);
        }
    }

    internal static void PushRounding() {
        ImGui.PushStyleVar(ImGuiStyleVar.WindowRounding, 8f);
        ImGui.PushStyleVar(ImGuiStyleVar.ChildRounding, 6f);
        ImGui.PushStyleVar(ImGuiStyleVar.FrameRounding, 5f);
        ImGui.PushStyleVar(ImGuiStyleVar.PopupRounding, 6f);
        ImGui.PushStyleVar(ImGuiStyleVar.GrabRounding, 5f);
    }

    internal static void PopRounding() => ImGui.PopStyleVar(5);

    internal static void Pop() {
        ImGui.PopStyleColor(Colours.Length);
    }
}
