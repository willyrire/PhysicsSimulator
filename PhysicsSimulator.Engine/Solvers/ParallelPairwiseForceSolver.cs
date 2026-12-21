using PhysicsSimulator.Engine.Bodies;
using PhysicsSimulator.Engine.Forces;
using PhysicsSimulator.Units.Vectors;

namespace PhysicsSimulator.Engine.Solvers;

public sealed class ParallelPairwiseForceSolver : IPairwiseForceSolver
{
    private Force[][] _forceBuffers = Array.Empty<Force[]>();
    private int _maxDegreeOfParallelism = Environment.ProcessorCount;
    public int MaxDegreeOfParallelism
    {
        get => _maxDegreeOfParallelism;
        set => _maxDegreeOfParallelism = value > 0 ? value : throw new ArgumentOutOfRangeException(nameof(value));
    }
    private void EnsureForceBuffers(int workers, int count)
    {
        if (_forceBuffers.Length != workers)
            _forceBuffers = new Force[workers][];

        for (int worker = 0; worker < workers; worker++)
        {
            if (_forceBuffers[worker] is null || _forceBuffers[worker].Length < count)
                _forceBuffers[worker] = new Force[count];
        }
    }

    public void Apply(IReadOnlyList<PhysicalBody> bodies, IReadOnlyList<IPairwiseForce> forces)
    {
        int count = bodies.Count;
        if (forces.Count == 0 || count < 2) return;
        int workers = Math.Min(MaxDegreeOfParallelism, count - 1);
        EnsureForceBuffers(workers, count);

        Parallel.For(0, workers, new ParallelOptions
        {
            MaxDegreeOfParallelism = workers
        }, worker =>
        {
            Force[] local = _forceBuffers[worker];
            Array.Fill(local, Force.Zero, 0, count);

            // Cyclic assignment balances the triangular pair loop.
            for (int i = worker; i < count - 1; i += workers)
            {
                PhysicalBody bodyA = bodies[i];
                for (int j = i + 1; j < count; j++)
                {
                    PhysicalBody bodyB = bodies[j];
                    foreach (IPairwiseForce interaction in forces)
                    {
                        Force force = interaction.Calculate(bodyA, bodyB);
                        local[i] += force;
                        local[j] -= force;
                    }
                }
            }
        });

        // Parallel.For has completed; no worker is writing to its buffer.
        // Merge in a fixed order without locks.
        for (int i = 0; i < count; i++)
        {
            Force total = Force.Zero;
            for (int worker = 0; worker < workers; worker++)
                total += _forceBuffers[worker][i];
            bodies[i].ApplyForce(total);
        }
    }

}
