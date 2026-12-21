using PhysicsSimulator.Units.Vectors;
using PhysicsSimulator.Units.Vectors.Electrics;

namespace PhysicsSimulator.Engine.Fields;

public interface IMagneticField
{
    MagneticField Evaluate(Position position);
}
