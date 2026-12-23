using PhysicsSimulator.Units.Vectors.Rotations;

namespace PhysicsSimulator.Units.Scalars;

public readonly struct MomentOfInertia
{
    public double KilogramMetersSquared { get; }

    public MomentOfInertia(double kilogramMetersSquared)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(
            kilogramMetersSquared
        );

        if (!double.IsFinite(kilogramMetersSquared))
            throw new ArgumentOutOfRangeException(
                nameof(kilogramMetersSquared),
                "Moment of inertia must be finite."
            );

        KilogramMetersSquared = kilogramMetersSquared;
    }

    public static MomentOfInertia Zero => new(0.0);

    public static MomentOfInertia FromKilogramMetersSquared(
        double value
    ) => new(value);

    public static MomentOfInertia operator + (MomentOfInertia a, MomentOfInertia b)
        => new(a.KilogramMetersSquared + b.KilogramMetersSquared);

    public static MomentOfInertia operator *(MomentOfInertia momentOfInertia, double Scalar)
        => new(momentOfInertia.KilogramMetersSquared * Scalar);

    public static MomentOfInertia operator *(double Scalar, MomentOfInertia momentOfInertia)
        => momentOfInertia * Scalar;

    public static MomentOfInertia operator /(MomentOfInertia momentOfInertia, double Scalar)
        => new(momentOfInertia.KilogramMetersSquared / Scalar);

    public static AngularMomentum operator *(MomentOfInertia momentOfInertia, AngularVelocity angularVelocity)
        => new(momentOfInertia.KilogramMetersSquared * angularVelocity.RadiansPerSecond);

    public static Torque operator *(MomentOfInertia momentOfInertia, AngularAcceleration angularAcceleration)
        => new(momentOfInertia.KilogramMetersSquared * angularAcceleration.RadiansPerSecondSquared);
}
