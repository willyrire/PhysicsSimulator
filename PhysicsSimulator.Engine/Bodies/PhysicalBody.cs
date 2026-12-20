using PhysicsSimulator.Mathematics;

namespace PhysicsSimulator.Engine
{
    public class PhysicalBody
    {
        public double Mass { get; }
        public Vector3D Position { get; private set; }
    }
}