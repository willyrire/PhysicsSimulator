using PhysicsSimulator.Mathematics;

namespace PhysicsSimulator.Units.Vectors
{
    public readonly struct Position
    {
        public Vector3D Meters { get; }

        public Position(Vector3D meters)
        {
            Meters = meters;
        }

        public Position(double x, double y, double z)
            : this(new Vector3D(x, y, z))
        {
        }

        public static Position Origin => new Position(0, 0, 0);
    }
}