namespace PhysicsSimulator.Configuration.Models
{
    public sealed class SimulationConfiguration
    {
        public required string Name { get; init; }

        public SimulationParameters Simulation { get; init; }
            = new();

        public EnvironmentConfiguration Environment { get; init; }
            = new();

        public required List<BodyConfiguration> Bodies { get; init; }
    }
}