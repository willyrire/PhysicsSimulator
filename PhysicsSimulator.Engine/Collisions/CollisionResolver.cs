using PhysicsSimulator.Mathematics;

using PhysicsSimulator.Engine.Bodies;

using PhysicsSimulator.Units.Vectors;
using PhysicsSimulator.Units.Scalars.Physics;

namespace PhysicsSimulator.Engine.Collisions;

public static class CollisionResolver
{
    private const double RestitutionThreshold = 0.1;

    public static void Resolve(CollisionContact contact)
    {
        ArgumentNullException.ThrowIfNull(contact);

        ResolveImpulses(contact);
        CorrectPenetration(contact);
    }

    private static void ResolveImpulses(
        CollisionContact contact
    )
    {
        Velocity relativeVelocity =
            GetRelativeVelocity(contact);

        double normalSpeed =
            relativeVelocity.Dot(contact.Normal);

        // Bodies are separating.
        if (normalSpeed >= 0.0)
            return;

        double restitution =
            Math.Abs(normalSpeed) < RestitutionThreshold
                ? 0.0
                : contact.Restitution;

        InverseMass effectiveInverseMass =
            GetEffectiveInverseMass(
                contact,
                contact.Normal
            );

        Velocity normalVelocity =
            relativeVelocity.ProjectOnto(contact.Normal);

        Impulse normalImpulse =
            (normalVelocity * -(1.0 + restitution)) /
            effectiveInverseMass;

        ApplyContactImpulse(contact, normalImpulse);

        ResolveFriction(contact, normalImpulse);
    }

    private static void ResolveFriction(
        CollisionContact contact,
        Impulse normalImpulse
    )
    {
        if (contact.Friction <= 0.0)
            return;

        // Recalculate after the normal impulse.
        Velocity relativeVelocity =
            GetRelativeVelocity(contact);

        Velocity normalVelocity =
            relativeVelocity.ProjectOnto(contact.Normal);

        Velocity tangentVelocity =
            relativeVelocity - normalVelocity;

        if (tangentVelocity.IsZero)
            return;

        Vector3D tangentDirection =
            tangentVelocity.GetDirection();

        InverseMass effectiveInverseMass =
            GetEffectiveInverseMass(
                contact,
                tangentDirection
            );

        Impulse tangentImpulse =
            -tangentVelocity / effectiveInverseMass;

        // Coulomb friction limit.
        tangentImpulse = tangentImpulse.ClampMagnitude(
            normalImpulse,
            contact.Friction
        );

        ApplyContactImpulse(contact, tangentImpulse);
    }

    private static Velocity GetRelativeVelocity(
        CollisionContact contact
    )
    {
        Velocity velocityA =
            contact.BodyA.GetVelocityAtPoint(contact.Point);

        Velocity velocityB =
            contact.BodyB?.GetVelocityAtPoint(contact.Point)
            ?? Velocity.Zero;

        return velocityA - velocityB;
    }

    private static InverseMass GetEffectiveInverseMass(
        CollisionContact contact,
        Vector3D direction
    )
    {
        InverseMass inverseMassA =
            contact.BodyA.GetEffectiveInverseMass(
                contact.Point,
                direction
            );

        InverseMass inverseMassB =
            contact.BodyB?.GetEffectiveInverseMass(
                contact.Point,
                direction
            ) ?? InverseMass.Zero;

        return inverseMassA + inverseMassB;
    }

    private static void ApplyContactImpulse(
        CollisionContact contact,
        Impulse impulse
    )
    {
        contact.BodyA.ApplyImpulse(
            impulse,
            contact.Point
        );

        contact.BodyB?.ApplyImpulse(
            -impulse,
            contact.Point
        );
    }

    private static void CorrectPenetration(
        CollisionContact contact
    )
    {
        PhysicalBody bodyA = contact.BodyA;
        PhysicalBody? bodyB = contact.BodyB;

        InverseMass inverseMassA = bodyA.InverseMass;

        InverseMass inverseMassB =
            bodyB?.InverseMass ?? InverseMass.Zero;

        InverseMass inverseMassSum =
            inverseMassA + inverseMassB;

        Displacement correction =
            Displacement.FromDirection(
                contact.Normal,
                contact.Penetration
            );

        double ratioA =
            inverseMassA.GetRatio(inverseMassSum);

        bodyA.SetPosition(
            bodyA.Position + correction * ratioA
        );

        if (bodyB is not null)
        {
            double ratioB =
                inverseMassB.GetRatio(inverseMassSum);

            bodyB.SetPosition(
                bodyB.Position - correction * ratioB
            );
        }
    }
}