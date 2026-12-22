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

    public static Vector3D operator *(AngularVelocity angularVelocity, Time time)
    {
        return angularVelocity.RadiansPerSecond * time.Seconds;
    }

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
}
