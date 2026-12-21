using PhysicsSimulator.Engine.Bodies;
using PhysicsSimulator.Engine.Forces;
using PhysicsSimulator.Units.Vectors;

namespace PhysicsSimulator.Engine.Solvers;

public sealed class SequentialPairwiseForceSolver : IPairwiseForceSolver
{
    private Force[] _buffer = Array.Empty<Force>();
    public void Apply(IReadOnlyList<PhysicalBody> bodies, IReadOnlyList<IPairwiseForce> forces)
    {
        if (forces.Count == 0 || bodies.Count < 2) return;
        if (_buffer.Length < bodies.Count) _buffer = new Force[bodies.Count];
        Array.Fill(_buffer, Force.Zero, 0, bodies.Count);
        for (int i = 0; i < bodies.Count - 1; i++)
        {
            PhysicalBody bodyA = bodies[i];
            for (int j = i + 1; j < bodies.Count; j++)
            {
                PhysicalBody bodyB = bodies[j];
                foreach (IPairwiseForce interaction in forces)
                {
                    Force force = interaction.Calculate(bodyA, bodyB);
                    _buffer[i] += force;
                    _buffer[j] -= force;
                }
            }
        }
        for (int i = 0; i < bodies.Count; i++)
            bodies[i].ApplyForce(_buffer[i]);
    }
}
