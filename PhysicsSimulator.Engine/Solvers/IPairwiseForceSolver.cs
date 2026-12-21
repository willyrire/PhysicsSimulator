using PhysicsSimulator.Engine.Bodies;
using PhysicsSimulator.Engine.Forces;
using PhysicsSimulator.Units.Vectors;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PhysicsSimulator.Engine.Solvers;

public interface IPairwiseForceSolver
{
    // Implementations must finish all work before returning.
    void Apply(IReadOnlyList<PhysicalBody> bodies, IReadOnlyList<IPairwiseForce> forces);
}
