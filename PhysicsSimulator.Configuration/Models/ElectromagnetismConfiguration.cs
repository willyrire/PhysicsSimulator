namespace PhysicsSimulator.Configuration.Models;

public sealed class ElectromagnetismConfiguration
{
    public bool Enabled { get; set; } = false;
    public double[] ElectricField { get; set; } = [0, 0, 0]; // N/C
    public double[] MagneticField { get; set; } = [0, 0, 0]; // T
}
