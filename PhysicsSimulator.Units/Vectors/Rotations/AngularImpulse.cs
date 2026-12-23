using PhysicsSimulator.Mathematics;

namespace PhysicsSimulator.Units.Vectors.Rotations;

public readonly struct AngularImpulse
{
    public Vector3D NewtonMeterSeconds { get; }

    public AngularImpulse(Vector3D newtonMeterSeconds)
        => NewtonMeterSeconds = newtonMeterSeconds;

    public static AngularImpulse Zero = new(Vector3D.Zero);
}
