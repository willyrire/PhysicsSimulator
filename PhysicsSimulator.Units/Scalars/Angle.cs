using PhysicsSimulator.Mathematics;
    
namespace PhysicsSimulator.Units.Scalars;

public readonly struct Angle
{
    public double Radians { get; }

    public Angle(double radians)
    {
        if(!double.IsFinite(radians))
            throw new ArgumentOutOfRangeException(nameof(radians));

        Radians = radians;
    }

    public double Degrees => Radians * (180.0 / Math.PI);

    public static Angle Zero => new Angle(0);

    public static Angle FromRadians(double radians) => new Angle(radians);

    public static Angle FromDegrees(double degrees)
        => new(degrees * (Math.PI / 180.0));
}
