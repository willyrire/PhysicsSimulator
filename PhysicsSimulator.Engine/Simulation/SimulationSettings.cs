using PhysicsSimulator.Units.Scalars;
using PhysicsSimulator.Units.Vectors;

namespace PhysicsSimulator.Engine.Simulation
{
    public class SimulationSettings
    {
        public Time FixedTimeStep { get; set; }
            = Time.FromSeconds(1.0 / 120.0);

        public double TimeScale { get; set; } = 1.0;

        public bool IsPaused { get; set; } = true;

        public bool GravityEnabled { get; set; } = true;

        public Acceleration Gravity { get; set; }
            = new Acceleration(0, -9.81, 0);
    }
}