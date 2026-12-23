using PhysicsSimulator.Mathematics;
using PhysicsSimulator.Units.Scalars;

namespace PhysicsSimulator.Units.Vectors.Rotations;

public readonly struct Torque
{
    public Vector3D NewtonMeters { get; }

    public Torque(Vector3D newtonMeters)
        => NewtonMeters = newtonMeters;

    public static Torque Zero = new(Vector3D.Zero);

    public static Torque operator +(Torque a, Torque b)
        => new(a.NewtonMeters + b.NewtonMeters);

    public static Torque operator -(Torque a, Torque b)
        => new(a.NewtonMeters - b.NewtonMeters);

    public static AngularImpulse operator *(Torque torque, Time time)
        => new(torque.NewtonMeters * time.Seconds);
}
