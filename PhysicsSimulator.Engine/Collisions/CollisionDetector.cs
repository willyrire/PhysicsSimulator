using PhysicsSimulator.Mathematics;

using PhysicsSimulator.Units.Scalars;
using PhysicsSimulator.Units.Vectors;

using PhysicsSimulator.Engine.Bodies;
using PhysicsSimulator.Engine.Collisions.Colliders;

namespace PhysicsSimulator.Engine.Collisions;

public static class CollisionDetector
{
    public static CollisionContact? DetectSpherePlane(
        PhysicalBody body,
        PlaneCollider plane,
        PhysicsMaterial planeMaterial
    )
    {
        if (body.Collider is not SphereCollider sphere)
            return null;

        Vector3D center = body.Position.Meters;

        double distance = plane.SignedDistanceTo(center);
        double radius = sphere.Radius.Meters;

        if (distance > radius)
            return null;

        double penetration = radius - distance;

        Vector3D contactPoint =
            center - plane.Normal * radius;

        double restitution = Math.Min(
            body.Material.Restitution,
            planeMaterial.Restitution
        );

        double friction =
            Math.Sqrt(body.Material.Friction) *
            Math.Sqrt(planeMaterial.Friction);

        return new CollisionContact(
            body,
            null,
            new Position(contactPoint),
            plane.Normal,
            Distance.FromMeters(penetration),
            restitution,
            friction
        );
    }

    public static CollisionContact? DetectSphereSphere(
        PhysicalBody bodyA,
        PhysicalBody bodyB
    )
    {
        if (ReferenceEquals(bodyA, bodyB))
            return null;

        if (bodyA.Collider is not SphereCollider sphereA ||
            bodyB.Collider is not SphereCollider sphereB)
        {
            return null;
        }

        Vector3D positionA = bodyA.Position.Meters;
        Vector3D positionB = bodyB.Position.Meters;

        Vector3D difference = positionA - positionB;

        double distance = difference.Magnitude();

        double radiusA = sphereA.Radius.Meters;
        double radiusB = sphereB.Radius.Meters;

        double combinedRadius = radiusA + radiusB;

        if (distance > combinedRadius)
            return null;

        Vector3D normal = distance > 0
            ? difference / distance
            : Vector3D.UnitX;

        double penetration = combinedRadius - distance;

        Vector3D pointA = positionA - normal * radiusA;
        Vector3D pointB = positionB + normal * radiusB;

        Vector3D contactPoint = (pointA + pointB) / 2.0;

        double restitution = Math.Min(
            bodyA.Material.Restitution,
            bodyB.Material.Restitution
        );

        double friction =
            Math.Sqrt(bodyA.Material.Friction) *
            Math.Sqrt(bodyB.Material.Friction);

        return new CollisionContact(
            bodyA,
            bodyB,
            new Position(contactPoint),
            normal,
            Distance.FromMeters(penetration),
            restitution,
            friction
        );
    }
}