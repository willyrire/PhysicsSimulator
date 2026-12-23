using PhysicsSimulator.Mathematics;
using PhysicsSimulator.Units.Scalars;
using PhysicsSimulator.Units.Scalars.Electrics;
using PhysicsSimulator.Units.Vectors.Electrics;

namespace PhysicsSimulator.Units.Vectors.Rotations;

public readonly struct AngularVelocity
{
    public Vector3D RadiansPerSecond { get; }

    public AngularVelocity(Vector3D radiansPerSecond)
    {
        RadiansPerSecond = radiansPerSecond;
    }

    public static AngularVelocity Zero => new(Vector3D.Zero);

    /// <summary>
    /// Permet de déterminer la vélocité angulaire.
    /// </summary>
    /// <param name="charge"></param>
    /// <param name="field"></param>
    /// <param name="mass"></param>
    /// <returns></returns>
    public static AngularVelocity FromCyclotron(
        ElectricCharge charge,
        MagneticField field,
        Mass mass
    )
    {
        return new AngularVelocity(
            field.Teslas * (charge.Coulombs / mass.Kilograms)
        );
    }

    public static AngularDisplacement operator *(AngularVelocity angularVelocity, Time time)
        => new(angularVelocity.RadiansPerSecond * time.Seconds);

    public static AngularVelocity operator +(AngularVelocity a, AngularVelocity b)
        => new(a.RadiansPerSecond + b.RadiansPerSecond);

    public static Torque Cross(AngularVelocity aV, AngularMomentum aM)
        => new(Vector3D.Cross(aV.RadiansPerSecond, aM.KilogramMetersSquaredPerSecond));

    public static Velocity Cross(AngularVelocity aV, Displacement d)
        => new(Vector3D.Cross(aV.RadiansPerSecond, d.Meters));
}
