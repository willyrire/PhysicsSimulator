using PhysicsSimulator.Mathematics;
using PhysicsSimulator.Units.Scalars;

namespace PhysicsSimulator.Units.Vectors.Rotations;

public readonly struct AngularMomentum
{
    public Vector3D KilogramMetersSquaredPerSecond { get; }

    public AngularMomentum(Vector3D kilogramMetersSquaredPerSecond)
        => KilogramMetersSquaredPerSecond = kilogramMetersSquaredPerSecond;

    public static AngularMomentum Zero = new(Vector3D.Zero);

    public static AngularMomentum operator +(AngularMomentum left, AngularMomentum right)
        => new(left.KilogramMetersSquaredPerSecond + right.KilogramMetersSquaredPerSecond);

    public static Energy operator *(AngularMomentum aM, AngularVelocity aV)
        => new(Vector3D.Dot(aM.KilogramMetersSquaredPerSecond, aV.RadiansPerSecond));
}
