using PhysicsSimulator.Mathematics;
using PhysicsSimulator.Engine.Bodies;

namespace PhysicsSimulator.Engine.Collisions
{
    public sealed class CollisionContact
    {
        public PhysicalBody BodyA { get; }

        public PhysicalBody? BodyB { get; }

        public Vector3D Point { get; }

        public Vector3D Normal { get; }

        public double Penetration { get; }

        public double Restitution { get; }

        public CollisionContact(
            PhysicalBody bodyA,
            PhysicalBody? bodyB,
            Vector3D point,
            Vector3D normal,
            double penetration,
            double restitution
        )
        {
            BodyA = bodyA;
            BodyB = bodyB;
            Point = point;
            Normal = normal;
            Penetration = penetration;
            Restitution = restitution;
        }
    }
}