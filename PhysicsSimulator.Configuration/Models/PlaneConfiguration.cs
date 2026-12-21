namespace PhysicsSimulator.Configuration.Models
{
    public sealed class PlaneConfiguration
    {
        public required string Id { get; init; }

        public double[] Normal { get; init; } = [0, 1, 0];

        public double Offset { get; init; } = 0;

        public MaterialConfiguration Material { get; init; } = new();
        public PlaneAppearanceConfiguration Appearance { get; init; } = new();
    }
}