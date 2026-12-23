using PhysicsSimulator.Units.Vectors;

namespace PhysicsSimulator.Units.Scalars.Physics;

public readonly struct InverseMass
{
    public double InverseKilograms { get; }

    public InverseMass(double inverseKilograms)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(
            inverseKilograms
        );

        if (!double.IsFinite(inverseKilograms))
            throw new ArgumentOutOfRangeException(
                nameof(inverseKilograms)
            );

        InverseKilograms = inverseKilograms;
    }

    public static InverseMass Zero
        => new(0.0);

    public static InverseMass FromMass(Mass mass)
        => new(1.0 / mass.Kilograms);

    public static InverseMass operator +(
        InverseMass a,
        InverseMass b
    )
        => new(a.InverseKilograms + b.InverseKilograms);

    public static Impulse operator /(
        Velocity velocity,
        InverseMass inverseMass
    )
    {
        if (inverseMass.InverseKilograms <= 0.0)
            throw new DivideByZeroException();

        return new Impulse(
            velocity.MetersPerSecond /
            inverseMass.InverseKilograms
        );
    }

    public double GetRatio(InverseMass other)
    {
        if (other.InverseKilograms <= 0.0)
            throw new DivideByZeroException();

        return InverseKilograms / other.InverseKilograms;
    }
}