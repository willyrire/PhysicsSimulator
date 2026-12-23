using PhysicsSimulator.Engine.Bodies;
using PhysicsSimulator.Engine.Forces;
using PhysicsSimulator.Units.Scalars;
using PhysicsSimulator.Units.Vectors;
using PhysicsSimulator.Engine.Integration;
using PhysicsSimulator.Engine.Collisions;
using PhysicsSimulator.Engine.Collisions.Colliders;
using PhysicsSimulator.Engine.Solvers;

namespace PhysicsSimulator.Engine.Simulation;

public class PhysicsWorld
{
    private readonly List<PhysicalBody> _bodies = new();
    private readonly List<IForce> _forces = new();
    private readonly List<IPairwiseForce> _pairwiseForces = new();
    private readonly List<(PlaneCollider Collider, PhysicsMaterial Material)> _staticPlanes = new();
    private readonly IIntegrator _integrator;
    private readonly IReadOnlyList<PhysicalBody> _readOnlyBodies;
    private readonly IPairwiseForceSolver _pairwiseSolver;
    private readonly IReadOnlyList<IPairwiseForce> _readOnlyPairwiseForces;
    private int _parallelThreshold = 256;
    private int _maxDegreeOfParallelism = Environment.ProcessorCount;

    public Time ElapsedTime { get; private set; } = Time.FromSeconds(0);
    public IReadOnlyList<PhysicalBody> Bodies => _readOnlyBodies;
    public bool EnableParallelism { get; set; } = true;

    public int ParallelThreshold
    {
        get => _parallelThreshold;
        set => _parallelThreshold = value > 0 ? value
            : throw new ArgumentOutOfRangeException(nameof(value));
    }

    public int MaxDegreeOfParallelism
    {
        get => _maxDegreeOfParallelism;
        set => _maxDegreeOfParallelism = value > 0 ? value
            : throw new ArgumentOutOfRangeException(nameof(value));
    }

    private bool ShouldParallelize => EnableParallelism &&
        MaxDegreeOfParallelism > 1 && _bodies.Count >= ParallelThreshold;

    public PhysicsWorld(IIntegrator integrator) : this(integrator, new AdaptivePairwiseForceSolver()) { }

    public PhysicsWorld(IIntegrator integrator, IPairwiseForceSolver pairwiseSolver)
    {
        ArgumentNullException.ThrowIfNull(pairwiseSolver);
        _pairwiseSolver = pairwiseSolver;
        _readOnlyPairwiseForces = _pairwiseForces.AsReadOnly();
        ArgumentNullException.ThrowIfNull(integrator);
        _integrator = integrator;
        _readOnlyBodies = _bodies.AsReadOnly();
    }

    public void AddBody(PhysicalBody body) => AddUnique(_bodies, body);
    public void RemoveBody(PhysicalBody body)
    {
        ArgumentNullException.ThrowIfNull(body);
        _bodies.Remove(body);
    }

    public void AddForce(IForce force) => AddUnique(_forces, force);
    public void RemoveForce(IForce force)
    {
        ArgumentNullException.ThrowIfNull(force);
        _forces.Remove(force);
    }

    public void AddPairwiseForce(IPairwiseForce force) => AddUnique(_pairwiseForces, force);
    public void RemovePairwiseForce(IPairwiseForce force)
    {
        ArgumentNullException.ThrowIfNull(force);
        _pairwiseForces.Remove(force);
    }

    private static void AddUnique<T>(List<T> items, T item) where T : class
    {
        ArgumentNullException.ThrowIfNull(item);
        if (!items.Contains(item))
            items.Add(item);
    }

    public void AddStaticPlane(PlaneCollider collider, PhysicsMaterial material)
    {
        ArgumentNullException.ThrowIfNull(collider);
        ArgumentNullException.ThrowIfNull(material);
        _staticPlanes.Add((collider, material));
    }

    // Call Step and collection mutations from a single owning thread.
    public void Step(Time deltaTime)
    {
        if (deltaTime.Seconds == 0)
            return;

        ApplyIndividualForces();
        ApplyPairwiseForces();

        ForEachBody(body =>
        {
            _integrator.Integrate(body, deltaTime);
            RotationIntegrator.Integrate(body, deltaTime);
        });

        ResolveStaticCollisions();
        ResolveDynamicCollisions();

        ElapsedTime = Time.FromSeconds(
            ElapsedTime.Seconds + deltaTime.Seconds
        );
    }

    private void ForEachBody(Action<PhysicalBody> action)
    {
        if (ShouldParallelize)
        {
            Parallel.ForEach(_bodies, new ParallelOptions
            {
                MaxDegreeOfParallelism = MaxDegreeOfParallelism
            }, action);
        }
        else
        {
            foreach (PhysicalBody body in _bodies)
                action(body);
        }
    }

    private void ApplyIndividualForces()
    {
        ForEachBody(body =>
        {
            body.ClearForces();

            foreach (IForce force in _forces)
            {
                if (force is LorentzForce lorentzForce)
                {
                    body.ApplyForce(
                        lorentzForce.CalculateElectricForce(body)
                    );

                    body.ApplyMagneticForce(
                        lorentzForce.CalculateMagneticForce(body)
                    );
                }
                else
                {
                    body.ApplyForce(force.Calculate(body));
                }
            }
        });
    }

    private void ApplyPairwiseForces()
    {
        if (_pairwiseForces.Count == 0 || _bodies.Count < 2) return;
        if (_pairwiseSolver is AdaptivePairwiseForceSolver adaptive)
        {
            adaptive.EnableParallelism = EnableParallelism;
            adaptive.ParallelThreshold = ParallelThreshold;
            adaptive.MaxDegreeOfParallelism = MaxDegreeOfParallelism;
        }
        _pairwiseSolver.Apply(_readOnlyBodies, _readOnlyPairwiseForces);
    }

    private void ResolveStaticCollisions()
    {
        if (_staticPlanes.Count == 0)
            return;

        ForEachBody(body =>
        {
            foreach (var plane in _staticPlanes)
            {
                CollisionContact? contact = CollisionDetector.DetectSpherePlane(
                    body, plane.Collider, plane.Material);
                if (contact is not null)
                    CollisionResolver.Resolve(contact);
            }
        });
    }

    private void ResolveDynamicCollisions()
    {
        // Keep sequential: contacts can share bodies and modify their state.
        for (int i = 0; i < _bodies.Count - 1; i++)
        {
            for (int j = i + 1; j < _bodies.Count; j++)
            {
                CollisionContact? contact = CollisionDetector.DetectSphereSphere(
                    _bodies[i], _bodies[j]);
                if (contact is not null)
                    CollisionResolver.Resolve(contact);
            }
        }
    }
}
