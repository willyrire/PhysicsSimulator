using PhysicsSimulator.Mathematics;

using PhysicsSimulator.Units.Scalars;
using PhysicsSimulator.Units.Scalars.Physics;
using PhysicsSimulator.Units.Vectors;
using PhysicsSimulator.Units.Vectors.Rotations;

namespace PhysicsSimulator.Units.Tensors;

public readonly struct InverseInertiaTensor
{
    public Matrix3D InverseKilogramMetersSquared { get; }

    public InverseInertiaTensor(Matrix3D inverseKilogramMetersSquared)
    {
        InverseKilogramMetersSquared = inverseKilogramMetersSquared;
    }

    public static InverseInertiaTensor Zero
        => new(Matrix3D.Zero);

    public static AngularAcceleration operator *(
        InverseInertiaTensor tensor,
        Torque torque
    ) => new(
        tensor.InverseKilogramMetersSquared * torque.NewtonMeters
    );

    public static AngularVelocity operator *(
        InverseInertiaTensor tensor,
        AngularMomentum momentum
    ) => new(
        tensor.InverseKilogramMetersSquared *
        momentum.KilogramMetersSquaredPerSecond
    );

    public static AngularVelocity operator *(
        InverseInertiaTensor tensor,
        AngularImpulse impulse
    ) => new(
        tensor.InverseKilogramMetersSquared *
        impulse.NewtonMeterSeconds
    );

    public InverseInertiaTensor Rotate(QuaternionD orientation)
    {
        Matrix3D rotation = orientation.ToMatrix3D();

        return new InverseInertiaTensor(
            rotation *
            InverseKilogramMetersSquared *
            rotation.Transpose()
        );
    }

    public InverseMass GetEffectiveInverseMass(
        Displacement offset,
        Vector3D direction
    )
    {
        Vector3D cross = Vector3D.Cross(
            offset.Meters,
            direction
        );

        Vector3D transformed =
            InverseKilogramMetersSquared * cross;

        double contribution = Vector3D.Dot(
            cross,
            transformed
        );

        return new InverseMass(contribution);
    }
}