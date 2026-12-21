using PhysicsSimulator.Units.Scalars;

namespace PhysicsSimulator.Engine.Collisions.Colliders
{
    public sealed class SphereCollider : ICollider
    {
        public Distance Radius { get; }

        public SphereCollider(Distance radius)
        {
            if (!double.IsFinite(radius.Meters) ||
                radius.Meters <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(radius)
                );
            }

            Radius = radius;
        }
    }
}