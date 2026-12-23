using PhysicsSimulator.Mathematics;
using PhysicsSimulator.Units.Scalars;

namespace PhysicsSimulator.Units.Vectors;

public readonly struct Impulse
{
    public Vector3D NewtonSeconds { get; }

    public Impulse(Vector3D newtonSeconds)
    {
        NewtonSeconds = newtonSeconds;
    }

    public Impulse(double x, double y, double z)
        : this(new Vector3D(x, y, z))
    {
    }

    public static Impulse Zero => new Impulse(0, 0, 0);

    /// <summary>
    /// Calcule la variation de vitesse produite par une impulsion.
    /// </summary>
    public static Velocity operator /(Impulse impulse, Mass mass)
    {
        if (mass.Kilograms <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(mass),
                "Mass must be strictly positive."
            );
        }

        return new Velocity(
            impulse.NewtonSeconds / mass.Kilograms
        );
    }

    public static Impulse operator *(
        Impulse impulse,
        double scalar
    )
    => new(impulse.NewtonSeconds * scalar);

    public static Impulse operator -(
        Impulse impulse
    )
        => new(-impulse.NewtonSeconds);

    public Impulse ClampMagnitude(
        Impulse reference,
        double coefficient
    )
    {
        if (!double.IsFinite(coefficient) || coefficient < 0)
            throw new ArgumentOutOfRangeException(
                nameof(coefficient)
            );

        double magnitude = NewtonSeconds.Magnitude();

        double maximum =
            reference.NewtonSeconds.Magnitude() *
            coefficient;

        if (magnitude == 0.0 || magnitude <= maximum)
            return this;

        return this * (maximum / magnitude);
    }
}