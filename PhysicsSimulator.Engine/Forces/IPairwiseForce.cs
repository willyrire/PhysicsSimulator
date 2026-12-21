using PhysicsSimulator.Engine.Bodies;
using PhysicsSimulator.Units.Vectors;

namespace PhysicsSimulator.Engine.Forces
{
    public interface IPairwiseForce
    {
        Force Calculate(PhysicalBody bodyA, PhysicalBody bodyB);
    }
}
