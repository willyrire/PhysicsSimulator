using PhysicsSimulator.Units.Vectors;
using PhysicsSimulator.Units.Vectors.Electrics;

namespace PhysicsSimulator.Engine.Fields;

public sealed class UniformMagneticField : IMagneticField
{
    private readonly MagneticField _field;

    public UniformMagneticField(MagneticField field)
    {
        _field = field;
    }

    public MagneticField Evaluate(Position position)
    {
        return _field;
    }
}
