using PhysicsSimulator.Engine.Bodies;
using PhysicsSimulator.Engine.Fields;
using PhysicsSimulator.Units.Vectors;
using PhysicsSimulator.Units.Vectors.Electrics;

namespace PhysicsSimulator.Engine.Forces;

public sealed class LorentzForce : IForce
{
    public IElectricField ElectricField { get; }
    public IMagneticField MagneticField { get; }

    public LorentzForce(
        IElectricField electricField,
        IMagneticField magneticField)
    {
        ArgumentNullException.ThrowIfNull(electricField);
        ArgumentNullException.ThrowIfNull(magneticField);

        ElectricField = electricField;
        MagneticField = magneticField;
    }

    public Force Calculate(PhysicalBody body)
    {
        if (body.Charge.Coulombs == 0)
            return Force.Zero;

        return CalculateElectricForce(body)
             + CalculateMagneticForce(body);
    }

    public Force CalculateElectricForce(PhysicalBody body)
    {
        return body.Charge * ElectricField.Evaluate(body.Position);
    }

    public Force CalculateMagneticForce(PhysicalBody body)
    {
        return body.Charge *
            (body.Velocity * MagneticField.Evaluate(body.Position));
    }
}