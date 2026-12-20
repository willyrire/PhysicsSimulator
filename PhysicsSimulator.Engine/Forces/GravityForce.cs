using PhysicsSimulator.Engine.Bodies;
using PhysicsSimulator.Units.Vectors;

namespace PhysicsSimulator.Engine.Forces
{

    public class GravityForce : IForce
    {
        public Acceleration Gravity { get; }

        public GravityForce(Acceleration gravity)
        {
            Gravity = gravity;
        }

        public Force Calculate(PhysicalBody body)
        {
            return Gravity * body.Mass;
        }
    }
}
