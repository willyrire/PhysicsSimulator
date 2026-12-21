using PhysicsSimulator.Engine.Bodies;
using PhysicsSimulator.Mathematics;
using PhysicsSimulator.Units.Constants;
using PhysicsSimulator.Units.Vectors;

namespace PhysicsSimulator.Engine.Forces
{
    public class GravitationalForce : IPairwiseForce
    {
        public Force Calculate(PhysicalBody bodyA, PhysicalBody bodyB)
        {
            Vector3D displacement = bodyB.Position.Meters - bodyA.Position.Meters;

            double distanceSquared = displacement.MagnitudeSquared();

            if (distanceSquared == 0)
            {
                return Force.Zero;
            }

            double magnitude = (PhysicalConstants.GravitationalConstant * bodyA.Mass.Kilograms * bodyB.Mass.Kilograms) / distanceSquared;

            Vector3D direction = displacement.Normalize();

            return new Force(direction * magnitude);
        }
    }
}