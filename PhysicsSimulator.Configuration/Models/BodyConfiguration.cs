namespace PhysicsSimulator.Configuration.Models
{
    public sealed class BodyConfiguration
    {
        public string? ParticleType { get; init; }

        public double? Charge { get; init; }

        public required string Id { get; init; }

        public required string Name { get; init; }

        public double? Mass { get; init; }

        public double[] Position { get; init; } = [0, 0, 0];

        public double[] Velocity { get; init; } = [0, 0, 0];

        public required GeometryConfiguration Geometry { get; init; }

        public ColliderConfiguration? Collider { get; init; }

        public MaterialConfiguration Material { get; init; } = new();

        public AppearanceConfiguration Appearance { get; init; } = new();

        public RotationConfiguration? Rotation { get; set; }
    }
}