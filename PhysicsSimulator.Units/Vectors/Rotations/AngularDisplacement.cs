using PhysicsSimulator.Mathematics;

namespace PhysicsSimulator.Units.Vectors.Rotations;

public readonly struct AngularDisplacement
{
    public Vector3D Radians { get; }

    public AngularDisplacement(Vector3D radians)
        => Radians = radians;

    public static AngularDisplacement Zero
        => new(Vector3D.Zero);

    public QuaternionD ToQuaternion()
    {
        double angle = Radians.Magnitude();

        if (angle == 0.0)
            return QuaternionD.Identity;

        return QuaternionD.FromAxisAngle(Radians, angle);
    }
}
