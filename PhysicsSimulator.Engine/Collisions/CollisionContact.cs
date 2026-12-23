using PhysicsSimulator.Mathematics;
using PhysicsSimulator.Engine.Bodies;
using PhysicsSimulator.Units.Scalars;
using PhysicsSimulator.Units.Vectors;

namespace PhysicsSimulator.Engine.Collisions;

public sealed class CollisionContact
{
    public PhysicalBody BodyA { get; }

    public PhysicalBody? BodyB { get; }

    public Position Point { get; }

    public Vector3D Normal { get; }

    public Distance Penetration { get; }

    public double Restitution { get; }

    public double Friction { get; }

    public CollisionContact(
        PhysicalBody bodyA,
        PhysicalBody? bodyB,
        Position point,
        Vector3D normal,
        Distance penetration,
        double restitution,
        double friction
    )
    {
        BodyA = bodyA;
        BodyB = bodyB;
        Point = point;
        Normal = normal;
        Penetration = penetration;
        Restitution = restitution;
        Friction = friction;
    }
}