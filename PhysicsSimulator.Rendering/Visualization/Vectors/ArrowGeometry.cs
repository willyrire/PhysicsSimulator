using OpenTK.Mathematics;

namespace PhysicsSimulator.Rendering.Visualization.Vectors;

public static class ArrowGeometry
{
    public const int VertexCount = 10;

    public static int Generate(
        Vector3 origin,
        Vector3 vector,
        Span<Vector3> vertices,
        float headRatio = 0.2f,
        float headWidthRatio = 0.5f)
    {
        if (vertices.Length < VertexCount)
            throw new ArgumentException(
                "Insufficient vertex capacity.",
                nameof(vertices)
            );

        float length = vector.Length;

        if (!float.IsFinite(length) || length <= 1e-8f)
            return 0;

        Vector3 direction = vector / length;

        Vector3 reference =
            MathF.Abs(Vector3.Dot(direction, Vector3.UnitY)) > 0.99f
                ? Vector3.UnitX
                : Vector3.UnitY;

        Vector3 right = Vector3.Normalize(
            Vector3.Cross(direction, reference)
        );

        Vector3 up = Vector3.Normalize(
            Vector3.Cross(direction, right)
        );

        float headLength = length * headRatio;
        float headWidth = headLength * headWidthRatio;

        Vector3 tip = origin + vector;

        Vector3 headBase =
            tip - direction * headLength;

        // Shaft
        vertices[0] = origin;
        vertices[1] = tip;

        // Arrowhead
        vertices[2] = tip;
        vertices[3] = headBase + right * headWidth;

        vertices[4] = tip;
        vertices[5] = headBase - right * headWidth;

        vertices[6] = tip;
        vertices[7] = headBase + up * headWidth;

        vertices[8] = tip;
        vertices[9] = headBase - up * headWidth;

        return VertexCount;
    }
}