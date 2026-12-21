using PhysicsSimulator.Engine.Bodies;
using PhysicsSimulator.Mathematics;
using PhysicsSimulator.Units;
using PhysicsSimulator.Units.Vectors;

namespace PhysicsSimulator.Engine.Collisions
{
    public static class CollisionResolver
    {
        public static void Resolve(CollisionContact contact)
        {
            if (contact.BodyB is not null)
            {
                ResolveDynamicCollision(contact);
                return;
            }

            var body = contact.BodyA;

            // Correct penetration
            if (contact.Penetration > 0)
            {
                Vector3D correction =
                    contact.Normal * contact.Penetration;

                body.SetPosition(
                    body.Position + new Displacement(correction)
                );
            }

            // Calculate normal velocity
            double normalVelocity = Vector3D.Dot(
                body.Velocity.MetersPerSecond,
                contact.Normal
            );

            // Do not apply an impulse if moving away
            if (normalVelocity >= 0)
                return;

            // Prevent small perpetual bounces
            double restitution =
                Math.Abs(normalVelocity) < 0.1
                    ? 0
                    : contact.Restitution;

            double magnitude =
                -(1 + restitution)
                * normalVelocity
                * body.Mass.Kilograms;

            Vector3D impulse =
                contact.Normal * magnitude;

            body.ApplyImpulse(new Impulse(impulse));
        }

        private static void ResolveDynamicCollision(
            CollisionContact contact
        )
        {
            PhysicalBody bodyA = contact.BodyA;
            PhysicalBody bodyB = contact.BodyB!;

            double inverseMassA = 1.0 / bodyA.Mass.Kilograms;
            double inverseMassB = 1.0 / bodyB.Mass.Kilograms;

            double inverseMassSum = inverseMassA + inverseMassB;

            // Correct penetration according to inverse masses
            if (contact.Penetration > 0)
            {
                Vector3D correction =
                    contact.Normal *
                    (contact.Penetration / inverseMassSum);

                bodyA.SetPosition(
                    bodyA.Position +
                    new Displacement(correction * inverseMassA)
                );

                bodyB.SetPosition(
                    bodyB.Position -
                    new Displacement(correction * inverseMassB)
                );
            }

            // Calculate relative velocity
            Vector3D relativeVelocity =
                bodyA.Velocity.MetersPerSecond -
                bodyB.Velocity.MetersPerSecond;

            double normalVelocity = Vector3D.Dot(
                relativeVelocity,
                contact.Normal
            );

            if (normalVelocity >= 0)
                return;

            double restitution =
                Math.Abs(normalVelocity) < 0.1
                    ? 0
                    : contact.Restitution;

            double magnitude =
                -(1 + restitution) *
                normalVelocity /
                inverseMassSum;

            Vector3D impulse = contact.Normal * magnitude;

            bodyA.ApplyImpulse(new Impulse(impulse));
            bodyB.ApplyImpulse(new Impulse(-impulse));
        }
    }
}