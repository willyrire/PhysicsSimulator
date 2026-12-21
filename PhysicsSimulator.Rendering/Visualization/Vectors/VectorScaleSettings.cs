namespace PhysicsSimulator.Rendering.Visualization.Vectors;

public sealed class VectorScaleSettings
{
    public VectorScaleMode Mode { get; set; }
        = VectorScaleMode.Normalized;

    public double ReferenceMagnitude { get; set; } = 1.0;

    public double Length { get; set; } = 2.0;

    public double MaxLength { get; set; } = 10.0;
}