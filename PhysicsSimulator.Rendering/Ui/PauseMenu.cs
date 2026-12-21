using ImGuiNET;
using System.Numerics;

namespace PhysicsSimulator.Rendering.UI;

public sealed class PauseMenu
{
    public event Action? ResumeRequested;
    public event Action? OpenSimulationRequested;
    public event Action? RestartRequested;
    public event Action? ExitRequested;

    public void Draw(bool hasSimulation)
    {
        Vector2 size = ImGui.GetIO().DisplaySize;

        ImGui.SetNextWindowPos(
            Vector2.Zero,
            ImGuiCond.Always
        );

        ImGui.SetNextWindowSize(
            size,
            ImGuiCond.Always
        );

        ImGuiWindowFlags flags =
            ImGuiWindowFlags.NoTitleBar |
            ImGuiWindowFlags.NoResize |
            ImGuiWindowFlags.NoMove |
            ImGuiWindowFlags.NoCollapse |
            ImGuiWindowFlags.NoSavedSettings |
            ImGuiWindowFlags.NoBringToFrontOnFocus;

        ImGui.Begin("##MainMenu", flags);

        DrawHeader();

        float contentWidth = MathF.Min(
            1100f,
            MathF.Max(1f, size.X - 80f)
        );

        bool showAnimation = size.X >= 800f;

        float leftWidth = showAnimation
            ? contentWidth * 0.48f
            : contentWidth;

        float left = (size.X - contentWidth) / 2f;

        float top = MathF.Max(
            100f,
            size.Y * 0.23f
        );

        ImGui.SetCursorPos(new Vector2(left, top));

        ImGui.BeginGroup();

        ImGui.TextColored(
            new Vector4(0.40f, 0.62f, 1f, 1f),
            "ENVIRONNEMENT SCIENTIFIQUE"
        );

        ImGui.Spacing();

        ImGui.SetWindowFontScale(1.9f);

        if (hasSimulation)
        {
            ImGui.TextUnformatted("Simulation");
            ImGui.TextUnformatted("en pause.");
        }
        else
        {
            ImGui.TextUnformatted("Explorez les lois");
            ImGui.TextUnformatted("de la physique.");
        }

        ImGui.SetWindowFontScale(1f);

        ImGui.Spacing();

        ImGui.PushTextWrapPos(
            ImGui.GetCursorPosX() + leftWidth
        );

        ImGui.TextColored(
            new Vector4(0.55f, 0.63f, 0.75f, 1f),
            "Simulez la matière, les forces et les interactions " +
            "dans un environnement tridimensionnel."
        );

        ImGui.PopTextWrapPos();

        ImGui.Dummy(new Vector2(0, 20));

        Vector2 buttonSize = new(
            MathF.Min(420f, leftWidth),
            52f
        );

        if (hasSimulation)
        {
            if (ImGui.Button(
                "Reprendre la simulation",
                buttonSize))
            {
                ResumeRequested?.Invoke();
            }
        }

        if (ImGui.Button(
            "Ouvrir une simulation",
            buttonSize))
        {
            OpenSimulationRequested?.Invoke();
        }

        ImGui.PushStyleColor(
            ImGuiCol.Button,
            new Vector4(0.09f, 0.13f, 0.20f, 1f)
        );

        ImGui.PushStyleColor(
            ImGuiCol.ButtonHovered,
            new Vector4(0.14f, 0.20f, 0.30f, 1f)
        );

        ImGui.PushStyleColor(
            ImGuiCol.ButtonActive,
            new Vector4(0.07f, 0.10f, 0.17f, 1f)
        );

        if (hasSimulation)
        {
            if (ImGui.Button(
                "Redémarrer la simulation",
                buttonSize))
            {
                RestartRequested?.Invoke();
            }
        }

        if (ImGui.Button(
            "Quitter le programme",
            buttonSize))
        {
            ExitRequested?.Invoke();
        }

        ImGui.PopStyleColor(3);

        ImGui.EndGroup();

        if (showAnimation)
        {
            Vector2 center = new(
                left + contentWidth * 0.76f,
                size.Y * 0.50f
            );

            float radius = MathF.Min(
                contentWidth * 0.19f,
                size.Y * 0.28f
            );

            AtomAnimation.Draw(center, radius);
        }

        DrawFooter(size);

        ImGui.End();
    }

    private static void DrawHeader()
    {
        ImGui.TextColored(
            new Vector4(0.48f, 0.60f, 0.78f, 1f),
            "SIMULATEUR DE PHYSIQUE"
        );

        ImGui.Separator();
    }

    private static void DrawFooter(Vector2 size)
    {
        ImGui.SetCursorPos(
            new Vector2(32, MathF.Max(0, size.Y - 65))
        );

        ImGui.Separator();

        ImGui.TextColored(
            new Vector4(0.30f, 0.80f, 0.55f, 1f),
            "Moteur initialisé"
        );

        ImGui.SameLine();

        ImGui.TextDisabled(
            " | OpenGL 3.3 / .NET 8"
        );
    }
}