namespace PhysicsSimulator.Configuration.Models
{
    public sealed class SimulationParameters
    {
        public double TimeStep { get; init; } = 1.0 / 120.0;

        public double TimeScale { get; init; } = 1.0;

        public string Integrator { get; init; }
            = "semiImplicitEuler";

        public bool StartPaused { get; init; } = false;

        public double RenderScale { get; set; } = 1.0;
    }
}