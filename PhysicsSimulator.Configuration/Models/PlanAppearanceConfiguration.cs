namespace PhysicsSimulator.Configuration.Models
{
    public sealed class PlaneAppearanceConfiguration
    {
        public bool IsVisible { get; init; } = true;

        public double Size { get; init; } = 20;

        public double[] Color { get; init; }
            = [0.35, 0.35, 0.35];
    }
}