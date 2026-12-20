using PhysicsSimulator.Engine.Bodies;
using PhysicsSimulator.Units.Vectors;

namespace PhysicsSimulator.Engine.Forces
{
    public interface IForce
    {
        Force Calculate(PhysicalBody body);
    }
}