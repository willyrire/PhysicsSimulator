using PhysicsSimulator.Engine.Bodies;
using PhysicsSimulator.Engine.Fields;
using PhysicsSimulator.Mathematics;
using PhysicsSimulator.Units.Scalars;
using PhysicsSimulator.Units.Vectors;
using PhysicsSimulator.Units.Vectors.Electrics;
using PhysicsSimulator.Units.Vectors.Rotations;

namespace PhysicsSimulator.Engine.Integration;

public sealed class BorisIntegrator : IMagneticIntegrator
{
    private readonly IMagneticField _magneticField;

    public BorisIntegrator(IMagneticField magneticField)
    {
        ArgumentNullException.ThrowIfNull(magneticField);

        _magneticField = magneticField;
    }

    public void Integrate(PhysicalBody body, Time deltaTime)
    {
        ArgumentNullException.ThrowIfNull(body);

        if (deltaTime.Seconds == 0) return;

        Time halfStep = deltaTime / 2.0;

        Acceleration a = body.NonMagneticAcceleration;
        MagneticField b = _magneticField.Evaluate(body.Position);

        AngularVelocity omega = AngularVelocity.FromCyclotron(
            body.Charge,
            b,
            body.Mass
        );

        Velocity vMinus = body.Velocity + a * halfStep;

        Vector3D t = (omega * halfStep).Radians;

        Vector3D s = (2.0 * t) / (1.0 + t.MagnitudeSquared());

        Velocity vPrime = vMinus + Velocity.Cross(vMinus, t);
        Velocity vPlus = vMinus + Velocity.Cross(vPrime, s);

        Velocity vNew = vPlus + a * halfStep;

        body.SetVelocity(vNew);
        body.SetPosition(body.Position + vNew * deltaTime);
    }
}
