using PhysicsSimulator.Units.Vectors;
using PhysicsSimulator.Units.Vectors.Electrics;

namespace PhysicsSimulator.Engine.Fields;

public interface IElectricField
{
    ElectricField Evaluate(Position position);
}
