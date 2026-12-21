using PhysicsSimulator.Units.Vectors;
using PhysicsSimulator.Units.Vectors.Electrics;

namespace PhysicsSimulator.Engine.Fields;

public sealed class UniformElectricField : IElectricField
{
    private readonly ElectricField _field;

    public UniformElectricField(ElectricField field)
    {
        _field = field;
    }

    public ElectricField Evaluate(Position position)
    {
        return _field;
    }
}
