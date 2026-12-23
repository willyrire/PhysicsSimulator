using PhysicsSimulator.Mathematics;
using PhysicsSimulator.Engine.Bodies;
using PhysicsSimulator.Units.Scalars;
using PhysicsSimulator.Units.Vectors.Rotations;

namespace PhysicsSimulator.Engine.Integration;

public static class RotationIntegrator
{
    public static void Integrate(
        PhysicalBody body,
        Time deltaTime
    )
    {
        if (!body.CanRotate)
            return;

        AngularVelocity angularVelocity =
            body.AngularVelocity +
            body.AngularAcceleration * deltaTime;

        AngularDisplacement displacement =
            angularVelocity * deltaTime;

        QuaternionD deltaRotation =
            displacement.ToQuaternion();

        QuaternionD orientation =
            deltaRotation * body.Orientation;

        body.SetAngularVelocity(angularVelocity);
        body.SetOrientation(orientation);
    }
}