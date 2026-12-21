using PhysicsSimulator.Engine.Bodies;
using PhysicsSimulator.Mathematics;
using PhysicsSimulator.Units.Scalars;
using PhysicsSimulator.Units.Vectors;
using System.Numerics;

namespace PhysicsSimulator.Engine.Forces;

public class NuclearForce : IPairwiseForce
{
    private const double EquilibriumDistance = 1.0e-15;
    private const double PotentialDepth = 8.0e-12;
    private const double RangeParameter = 1.0e15;
    public Force Calculate(
        PhysicalBody bodyA,
        PhysicalBody bodyB
    )
    {
        if (!bodyA.IsNucleon || !bodyB.IsNucleon)
            return Force.Zero;

        Vector3D distance = bodyA.Position.Meters - bodyB.Position.Meters;
        double r = distance.Magnitude();

        if (r == 0) return Force.Zero;

        double x = Math.Exp(-RangeParameter * (r - EquilibriumDistance));

        return new Force(2 * RangeParameter * PotentialDepth * x * (x - 1.0) * distance/r);
    }
}
