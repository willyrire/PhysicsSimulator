namespace PhysicsSimulator.Configuration.Models
{
    public sealed class AppearanceConfiguration
    {
        public double[] Color { get; init; }
            = [0.2, 0.5, 1.0];

        public bool IsVisible { get; init; } = true;
    }
}