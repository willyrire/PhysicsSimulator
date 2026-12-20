using PhysicsSimulator.Mathematics;

namespace PhysicsSimulator.Units.Vectors
{
    public readonly struct Impulse
    {
        public Vector3D NewtonSeconds { get; }

        public Impulse(Vector3D newtonSeconds)
        {
            NewtonSeconds = newtonSeconds;
        }

        public Impulse(double x, double y, double z)
            : this(new Vector3D(x, y, z))
        {
        }

        public static Impulse Zero => new Impulse(0, 0, 0);
    }
}