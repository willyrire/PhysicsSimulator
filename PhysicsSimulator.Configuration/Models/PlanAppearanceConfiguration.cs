namespace PhysicsSimulator.Configuration.Models
{
    public sealed class PlaneAppearanceConfiguration
    {
        public double Size { get; init; } = 20.0;

        public double[] Color { get; init; }
            = [0.5, 0.5, 0.5];

        public bool IsVisible { get; init; } = true;

        public string? TextureUrl { get; init; }
    }
}