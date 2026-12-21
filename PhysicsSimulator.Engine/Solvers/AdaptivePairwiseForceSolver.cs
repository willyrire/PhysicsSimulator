using PhysicsSimulator.Engine.Bodies;
using PhysicsSimulator.Engine.Forces;

namespace PhysicsSimulator.Engine.Solvers;

public sealed class AdaptivePairwiseForceSolver : IPairwiseForceSolver
{
    private readonly SequentialPairwiseForceSolver _sequential = new();
    private readonly ParallelPairwiseForceSolver _parallel = new();
    private int _parallelThreshold = 256;
    public bool EnableParallelism { get; set; } = true;
    public int ParallelThreshold
    {
        get => _parallelThreshold;
        set => _parallelThreshold = value > 0 ? value : throw new ArgumentOutOfRangeException(nameof(value));
    }
    public int MaxDegreeOfParallelism
    {
        get => _parallel.MaxDegreeOfParallelism;
        set => _parallel.MaxDegreeOfParallelism = value;
    }
    public void Apply(IReadOnlyList<PhysicalBody> bodies, IReadOnlyList<IPairwiseForce> forces)
    {
        if (forces.Count == 0 || bodies.Count < 2) return;
        IPairwiseForceSolver solver = EnableParallelism && MaxDegreeOfParallelism > 1 && bodies.Count >= ParallelThreshold
            ? _parallel : _sequential;
        solver.Apply(bodies, forces);
    }
}
