using OpenTK.Mathematics;

namespace PhysicsSimulator.Rendering.Visualization.Vectors;

public static class VectorScaler
{
    public static Vector3 Scale(
        double x,
        double y,
        double z,
        VectorScaleSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        if (!double.IsFinite(x) ||
            !double.IsFinite(y) ||
            !double.IsFinite(z))
            return Vector3.Zero;

        if (!double.IsFinite(settings.ReferenceMagnitude) ||
            settings.ReferenceMagnitude <= 0 ||
            !double.IsFinite(settings.Length) ||
            settings.Length <= 0 ||
            !double.IsFinite(settings.MaxLength) ||
            settings.MaxLength <= 0 ||
            settings.MaxLength > float.MaxValue)
        {
            throw new ArgumentOutOfRangeException(
                nameof(settings));
        }

        double max = Math.Max(
            Math.Abs(x),
            Math.Max(Math.Abs(y), Math.Abs(z))
        );

        if (max == 0)
            return Vector3.Zero;

        double nx = x / max;
        double ny = y / max;
        double nz = z / max;

        double norm = Math.Sqrt(
            nx * nx + ny * ny + nz * nz
        );

        double ratio =
            (max / settings.ReferenceMagnitude) * norm;

        double length = settings.Mode switch
        {
            VectorScaleMode.Proportional =>
                ratio * settings.Length,

            VectorScaleMode.Normalized =>
                settings.Length,

            VectorScaleMode.Logarithmic =>
                Math.Log10(1.0 + ratio) *
                settings.Length,

            _ => throw new ArgumentOutOfRangeException(
                nameof(settings.Mode))
        };

        length = Math.Min(length, settings.MaxLength);

        return new Vector3(
            (float)(nx / norm * length),
            (float)(ny / norm * length),
            (float)(nz / norm * length)
        );
    }
}