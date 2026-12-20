using PhysicsSimulator.Mathematics;

namespace PhysicsSimulator.Units.Vectors
{
    public readonly struct Velocity
    {
        public Vector3D MetersPerSecond { get; }

        public Velocity(Vector3D metersPerSecond)
        {
            MetersPerSecond = metersPerSecond;
        }

        public Velocity(double x, double y, double z)
            : this(new Vector3D(x, y, z))
        {
        }

        public static Velocity Zero => new Velocity(0, 0, 0);
    }
}