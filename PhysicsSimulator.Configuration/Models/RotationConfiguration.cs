namespace PhysicsSimulator.Configuration.Models;

public class RotationConfiguration
{
    public bool Enabled { get; set; } = true;

    public double[] AngularVelocity { get; set; }
        = [0.0, 0.0, 0.0];

    public double[] Orientation { get; set; }
        = [1.0, 0.0, 0.0, 0.0];
}
