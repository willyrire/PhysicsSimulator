using PhysicsSimulator.Mathematics;
using PhysicsSimulator.Units.Scalars;
using PhysicsSimulator.Units.Vectors.Rotations;

namespace PhysicsSimulator.Units.Vectors;

public readonly struct Displacement
{
    public Vector3D Meters { get; }

    public Displacement(Vector3D meters)
    {
        Meters = meters;
    }

    public Displacement(double x, double y, double z)
        : this(new Vector3D(x, y, z))
    {
    }

    public static Displacement Zero => new Displacement(0, 0, 0);

    public static Torque Cross(
        Displacement displacement,
        Force force
    )
        => new(Vector3D.Cross(
            displacement.Meters,
            force.Newtons
        ));

    public static AngularImpulse Cross(
        Displacement displacement,
        Impulse impulse
    )
        => new(Vector3D.Cross(
            displacement.Meters,
            impulse.NewtonSeconds
        ));

    public static Displacement FromDirection(
        Vector3D direction,
        Distance distance
    )
        => new(direction * distance.Meters);

    public static Displacement operator *(
            Displacement displacement,
            double scalar
        )
        => new(displacement.Meters * scalar);
}