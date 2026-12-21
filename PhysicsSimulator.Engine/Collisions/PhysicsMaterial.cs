namespace PhysicsSimulator.Engine.Collisions
{
    public sealed class PhysicsMaterial
    {
        public double Restitution { get; }

        public double Friction { get; }

        public PhysicsMaterial(
            double restitution = 0.5,
            double friction = 0.3
        )
        {
            if (!double.IsFinite(restitution) ||
                restitution < 0 || restitution > 1)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(restitution)
                );
            }

            if (!double.IsFinite(friction) ||
                friction < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(friction)
                );
            }

            Restitution = restitution;
            Friction = friction;
        }
    }
}