using ImGuiNET;
using System.Numerics;

namespace PhysicsSimulator.Rendering.UI;

public static class AtomAnimation
{
    public static void Draw(Vector2 center, float radius)
    {
        ImDrawListPtr draw = ImGui.GetWindowDrawList();

        float time = (float)ImGui.GetTime();

        // Background glow
        for (int i = 20; i > 0; i--)
        {
            draw.AddCircleFilled(
                center,
                radius * i / 20f,
                Color(0.15f, 0.35f, 0.85f, 0.012f),
                64
            );
        }

        // Electron trajectories
        for (int orbit = 0; orbit < 3; orbit++)
        {
            float rotation =
                orbit * MathF.PI / 3f + time * 0.15f;

            const int segments = 128;

            for (int i = 0; i < segments; i++)
            {
                float a = i * MathF.Tau / segments;
                float b = (i + 1) * MathF.Tau / segments;

                draw.AddLine(
                    GetOrbitPoint(center, radius, rotation, a),
                    GetOrbitPoint(center, radius, rotation, b),
                    Color(0.35f, 0.58f, 0.95f, 0.35f),
                    1.5f
                );
            }

            float phase =
                time * (1.2f + orbit * 0.25f) +
                orbit * MathF.Tau / 3f;

            Vector2 electron = GetOrbitPoint(
                center,
                radius,
                rotation,
                phase
            );

            // Electron glow
            for (int i = 8; i > 0; i--)
            {
                draw.AddCircleFilled(
                    electron,
                    i * 2f,
                    Color(0.3f, 0.6f, 1f, 0.025f)
                );
            }

            draw.AddCircleFilled(
                electron,
                5f,
                Color(0.65f, 0.85f, 1f, 1f)
            );
        }

        // Nucleus
        for (int i = 0; i < 13; i++)
        {
            float angle = i * 2.39996f;
            float distance = MathF.Sqrt(i) * radius * 0.045f;

            Vector2 position = center + new Vector2(
                MathF.Cos(angle) * distance,
                MathF.Sin(angle) * distance
            );

            uint color = i % 2 == 0
                ? Color(0.88f, 0.38f, 0.48f, 1f)
                : Color(0.55f, 0.65f, 0.85f, 1f);

            draw.AddCircleFilled(
                position,
                radius * 0.065f,
                color
            );
        }
    }

    private static Vector2 GetOrbitPoint(
        Vector2 center,
        float radius,
        float rotation,
        float phase)
    {
        float x = radius * MathF.Cos(phase);
        float y = radius * 0.38f * MathF.Sin(phase);

        float cos = MathF.Cos(rotation);
        float sin = MathF.Sin(rotation);

        return center + new Vector2(
            x * cos - y * sin,
            x * sin + y * cos
        );
    }

    private static uint Color(
        float r, float g, float b, float a)
    {
        return ImGui.ColorConvertFloat4ToU32(
            new Vector4(r, g, b, a)
        );
    }
}