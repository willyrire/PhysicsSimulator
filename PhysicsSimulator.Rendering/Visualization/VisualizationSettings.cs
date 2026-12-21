namespace PhysicsSimulator.Rendering.Visualization;
using PhysicsSimulator.Rendering.Visualization.Vectors;

public sealed class VisualizationSettings
{
    public bool ShowTrails { get; set; } = true;
    public bool ShowVelocityVectors { get; set; }
    public bool ShowAccelerationVectors { get; set; }
    public bool ShowForceVectors { get; set; }
    public bool ShowElectricField { get; set; }
    public bool ShowMagneticField { get; set; }
    public bool ShowElectricFieldLines { get; set; }
    public bool ShowMagneticFieldLines { get; set; }
    public bool ShowBodyInspector { get; set; }

    public VectorScaleSettings VelocityScale { get; } = new() { Length = 2.5 };
    public VectorScaleSettings AccelerationScale { get; } = new() { Length = 1.5 };
    public VectorScaleSettings ForceScale { get; } = new() { Length = 3.0 };
    public VectorScaleSettings ElectricFieldScale { get; } = new();
    public VectorScaleSettings MagneticFieldScale { get; } = new();
}