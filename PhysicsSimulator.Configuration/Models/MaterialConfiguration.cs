namespace PhysicsSimulator.Configuration.Models
{
    public sealed class MaterialConfiguration
    {
        public double Restitution { get; init; } = 0.5;

        public double Friction { get; init; } = 0.3;
    }
}