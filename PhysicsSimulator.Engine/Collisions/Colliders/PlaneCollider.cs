using PhysicsSimulator.Mathematics;

namespace PhysicsSimulator.Engine.Collisions.Colliders
{
    public sealed class PlaneCollider : ICollider
    {
        public Vector3D Normal { get; }

        public double Offset { get; }

        public PlaneCollider(
            Vector3D normal,
            double offset = 0
        )
        {
            if (normal.IsZero)
                throw new ArgumentException(
                    "Plane normal cannot be zero.",
                    nameof(normal)
                );

            if (!double.IsFinite(offset))
                throw new ArgumentOutOfRangeException(
                    nameof(offset)
                );

            Normal = normal.Normalize();
            Offset = offset;
        }

        public double SignedDistanceTo(Vector3D point)
        {
            return Vector3D.Dot(Normal, point) - Offset;
        }
    }
}