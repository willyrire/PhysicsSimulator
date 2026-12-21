using ImGuiNET;
using System.Numerics;

namespace PhysicsSimulator.Rendering.UI;

public static class ImGuiTheme
{
    public static void Apply()
    {
        ImGui.StyleColorsDark();

        ImGuiStylePtr style = ImGui.GetStyle();

        style.WindowRounding = 14f;
        style.FrameRounding = 8f;
        style.ChildRounding = 10f;
        style.PopupRounding = 10f;
        style.GrabRounding = 6f;
        style.ScrollbarRounding = 8f;

        style.WindowPadding = new Vector2(32, 28);
        style.FramePadding = new Vector2(18, 12);
        style.ItemSpacing = new Vector2(12, 14);

        style.WindowBorderSize = 0f;
        style.FrameBorderSize = 0f;

        var colors = style.Colors;

        colors[(int)ImGuiCol.WindowBg] =
            new Vector4(0.035f, 0.055f, 0.09f, 1f);

        colors[(int)ImGuiCol.Text] =
            new Vector4(0.92f, 0.95f, 1f, 1f);

        colors[(int)ImGuiCol.TextDisabled] =
            new Vector4(0.48f, 0.56f, 0.68f, 1f);

        colors[(int)ImGuiCol.Button] =
            new Vector4(0.19f, 0.39f, 0.82f, 1f);

        colors[(int)ImGuiCol.ButtonHovered] =
            new Vector4(0.27f, 0.49f, 0.94f, 1f);

        colors[(int)ImGuiCol.ButtonActive] =
            new Vector4(0.14f, 0.30f, 0.68f, 1f);

        colors[(int)ImGuiCol.Border] =
            new Vector4(0.15f, 0.20f, 0.28f, 1f);

        colors[(int)ImGuiCol.Separator] =
            new Vector4(0.15f, 0.20f, 0.28f, 1f);
    }
}