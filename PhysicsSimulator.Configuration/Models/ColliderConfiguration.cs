namespace PhysicsSimulator.Configuration.Models
{
    public sealed class ColliderConfiguration
    {
        public required string Type { get; init; }

        public double Radius { get; init; } = 1;
    }
}