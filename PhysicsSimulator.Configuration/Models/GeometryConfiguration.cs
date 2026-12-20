namespace PhysicsSimulator.Configuration.Models
{
    public sealed class GeometryConfiguration
    {
        public required string Type { get; init; }

        public double Radius { get; init; } = 1.0;

        public double Size { get; init; } = 1.0;
    }
}