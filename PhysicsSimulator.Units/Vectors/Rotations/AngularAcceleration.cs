using PhysicsSimulator.Mathematics;
using PhysicsSimulator.Units.Scalars;
using PhysicsSimulator.Units.Tensors;

namespace PhysicsSimulator.Units.Vectors.Rotations;

public readonly struct AngularAcceleration
{
    public Vector3D RadiansPerSecondSquared { get; }

    public AngularAcceleration(Vector3D radiansPerSecondSquared)
        => RadiansPerSecondSquared = radiansPerSecondSquared;

    public static AngularAcceleration Zero
        => new(Vector3D.Zero);

    /*
     * Opérations mathématiques
     */

    public static AngularVelocity operator *(AngularAcceleration aa, Time t)
        => new(aa.RadiansPerSecondSquared * t.Seconds);

    public static AngularVelocity operator *(Time t, AngularAcceleration aa)
        => aa * t;

    public static Torque operator *(InertiaTensor it, AngularAcceleration aa)
        => new(it.KilogramMetersSquared * aa.RadiansPerSecondSquared);

    public static AngularAcceleration operator + (AngularAcceleration a, AngularAcceleration b)
        => new(a.RadiansPerSecondSquared + b.RadiansPerSecondSquared);

    public static AngularAcceleration operator - (AngularAcceleration a, AngularAcceleration b)
        => new(a.RadiansPerSecondSquared - b.RadiansPerSecondSquared);

    public static AngularAcceleration operator -(AngularAcceleration angularAcceleration)
        => new(-angularAcceleration.RadiansPerSecondSquared);

    public static AngularAcceleration operator *(AngularAcceleration angularAcceleration, double Scalar)
        => new(angularAcceleration.RadiansPerSecondSquared * Scalar);

    public static AngularAcceleration operator /(AngularAcceleration aa, double scalar)
        => new(aa.RadiansPerSecondSquared / scalar);

    public static Torque operator *(AngularAcceleration aa, MomentOfInertia momentOfInertia)
        => new(aa.RadiansPerSecondSquared * momentOfInertia.KilogramMetersSquared);
}
