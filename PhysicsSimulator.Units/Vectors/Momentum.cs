using PhysicsSimulator.Mathematics;

namespace PhysicsSimulator.Units.Vectors
{
    public readonly struct Momentum
    {
        public Vector3D KilogramMetersPerSecond { get; }

        public Momentum(Vector3D kilogramMetersPerSecond)
        {
            KilogramMetersPerSecond = kilogramMetersPerSecond;
        }

        public Momentum(double x, double y, double z)
            : this(new Vector3D(x, y, z))
        {
        }

        public static Momentum Zero => new Momentum(0, 0, 0);
    }
}