using PhysicsSimulator.Engine.Bodies;
using PhysicsSimulator.Mathematics;
using PhysicsSimulator.Units.Scalars;
using PhysicsSimulator.Units.Vectors;
using PhysicsSimulator.Units.Constants;

namespace PhysicsSimulator.Engine.Forces
{
    public class ElectrostaticForce : IPairwiseForce
    {
        public Force Calculate(PhysicalBody bodyA, PhysicalBody bodyB)
        {
            /**
             * Si une des deux particule à une charge nulle
             */
            if (bodyA.Charge.Coulombs == 0 || bodyB.Charge.Coulombs == 0)
            {
                return Force.Zero;
            }

            Vector3D direction = bodyA.Position.Meters - bodyB.Position.Meters;
            double distanceSquared = direction.MagnitudeSquared(); // m²

            if (distanceSquared == 0)
            {
                return Force.Zero;
            }

            double forceCoefficient = PhysicalConstants.CoulombConstant * bodyA.Charge.Coulombs * bodyB.Charge.Coulombs / distanceSquared;

            return new Force(direction.Normalize() * forceCoefficient);
        }
    }
}
