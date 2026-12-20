using PhysicsSimulator.Mathematics;

namespace PhysicsSimulator.Units.Vectors
{
    public readonly struct Force
    {
        public Vector3D Newtons { get; }

        public Force(Vector3D newtons)
        {
            Newtons = newtons;
        }

        public Force(double x, double y, double z)
            : this(new Vector3D(x, y, z))
        {
        }

        public static Force Zero => new Force(0, 0, 0);
    }
}