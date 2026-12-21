namespace PhysicsSimulator.Configuration.Models
{
    public sealed class EnvironmentConfiguration
    {
        public GravityConfiguration Gravity { get; init; } = new();

        public List<PlaneConfiguration> Planes { get; init; } = new();
    }
}