using PhysicsSimulator.Engine.Bodies;
using PhysicsSimulator.Units.Scalars;

namespace PhysicsSimulator.Engine.Integration
{
    public interface IIntegrator
    {
        void Integrate(PhysicalBody body, Time deltaTime);
    }
}
