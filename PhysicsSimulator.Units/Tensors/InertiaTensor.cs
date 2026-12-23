using PhysicsSimulator.Mathematics;
using PhysicsSimulator.Units.Vectors.Rotations;

namespace PhysicsSimulator.Units.Tensors;

public readonly struct InertiaTensor
{
    public Matrix3D KilogramMetersSquared { get; }

    public InertiaTensor(Matrix3D kilogramMetersSquared)
        => KilogramMetersSquared = kilogramMetersSquared;

    public static InertiaTensor Zero
        => new(Matrix3D.Zero);

    public static AngularMomentum operator *(InertiaTensor a, AngularVelocity aV)
        => new(a.KilogramMetersSquared * aV.RadiansPerSecond);

    public InverseInertiaTensor Inverse()
        => new(KilogramMetersSquared.Inverse());

    public InertiaTensor Rotate(QuaternionD rotation)
    {
        Matrix3D matrix = rotation.ToMatrix3D();

        return new InertiaTensor(
            matrix *
            KilogramMetersSquared *
            matrix.Transpose()
        );
    }
}
