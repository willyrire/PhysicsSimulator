using PhysicsSimulator.Mathematics;

namespace PhysicsSimulator.Units.Vectors
{
    public readonly struct Acceleration
    {
        public Vector3D MetersPerSecondSquared { get; }

        public Acceleration(Vector3D metersPerSecondSquared)
        {
            MetersPerSecondSquared = metersPerSecondSquared;
        }

        public Acceleration(double x, double y, double z)
            : this(new Vector3D(x, y, z))
        {
        }

        public static Acceleration Zero => new Acceleration(0, 0, 0);
    }
}