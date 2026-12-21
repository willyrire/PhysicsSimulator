using PhysicsSimulator.Engine.Bodies;
using PhysicsSimulator.Mathematics;
using PhysicsSimulator.Units.Vectors;
using PhysicsSimulator.Units.Vectors.Electrics;

namespace PhysicsSimulator.Engine.Forces;

public sealed class LorentzForce : IForce
{
    public ElectricField ElectricField { get; }
    public MagneticField MagneticField { get; }

    public LorentzForce(
        ElectricField electricField,
        MagneticField magneticField
    )
    {
        ElectricField = electricField;
        MagneticField = magneticField;
    }

    public Force Calculate(PhysicalBody body)
    {
        return body.Charge * (ElectricField + body.Velocity * MagneticField);
    }
}