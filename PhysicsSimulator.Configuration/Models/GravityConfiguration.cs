namespace PhysicsSimulator.Configuration.Models
{
    public sealed class GravityConfiguration
    {
        public bool Enabled { get; init; } = true;

        public double[] Acceleration { get; init; }
            = [0, -9.81, 0];
    }
}