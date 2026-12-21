using PhysicsSimulator.Engine.Bodies;
using PhysicsSimulator.Engine.Forces;
using PhysicsSimulator.Units.Scalars;
using PhysicsSimulator.Engine.Integration;
using PhysicsSimulator.Engine.Collisions;
using PhysicsSimulator.Engine.Collisions.Colliders;
using PhysicsSimulator.Units.Vectors;

namespace PhysicsSimulator.Engine.Simulation
{
    public class PhysicsWorld
    {
        private readonly List<(PlaneCollider Collider, PhysicsMaterial Material)> _staticPlanes = new();
        public Time ElapsedTime { get; private set; } = Time.FromSeconds(0);
        private readonly List<PhysicalBody> _bodies = new();
        private readonly List<IForce> _forces = new();
        private readonly List<IPairwiseForce> _pairwiseForces = new();

        private readonly IIntegrator _integrator;

        public IReadOnlyList<PhysicalBody> Bodies => _bodies.AsReadOnly();

        public PhysicsWorld(IIntegrator integrator)
        {
            ArgumentNullException.ThrowIfNull(integrator);

            _integrator = integrator;
        }

        public void AddBody(PhysicalBody body)
        {
            ArgumentNullException.ThrowIfNull(body);

            if (!_bodies.Contains(body))
            {
                _bodies.Add(body);
            }
        }

        public void RemoveBody(PhysicalBody body)
        {
            ArgumentNullException.ThrowIfNull(body);

            _bodies.Remove(body);
        }

        public void AddForce(IForce force)
        {
            ArgumentNullException.ThrowIfNull(force);

            if (!_forces.Contains(force))
            {
                _forces.Add(force);
            }

        }

        public void RemoveForce(IForce force)
        {
            ArgumentNullException.ThrowIfNull(force);

            _forces.Remove(force);
        }

        public void Step(Time deltaTime)
        {
            if (deltaTime.Seconds == 0)
                return;

            // Clear accumulated forces
            foreach (PhysicalBody body in _bodies)
            {
                body.ClearForces();
            }

            // Apply individual forces
            foreach (PhysicalBody body in _bodies)
            {
                foreach (IForce force in _forces)
                {
                    body.ApplyForce(force.Calculate(body));
                }
            }

            // Apply interactions between bodies
            ApplyPairwiseForces();

            // Integrate motion
            foreach (PhysicalBody body in _bodies)
            {
                _integrator.Integrate(body, deltaTime);
            }

            // Resolve collisions
            ResolveCollisions();

            // Advance simulation time
            ElapsedTime = Time.FromSeconds(
                ElapsedTime.Seconds + deltaTime.Seconds
            );
        }

        public void AddStaticPlane(
            PlaneCollider collider,
            PhysicsMaterial material
        )
        {
            ArgumentNullException.ThrowIfNull(collider);
            ArgumentNullException.ThrowIfNull(material);

            _staticPlanes.Add((collider, material));
        }

        private void ResolveCollisions()
        {
            // Resolve collisions between bodies and static planes
            foreach (PhysicalBody body in _bodies)
            {
                foreach (var plane in _staticPlanes)
                {
                    CollisionContact? contact =
                        CollisionDetector.DetectSpherePlane(
                            body,
                            plane.Collider,
                            plane.Material
                        );

                    if (contact is not null)
                        CollisionResolver.Resolve(contact);
                }
            }

            // Resolve collisions between dynamic bodies
            for (int i = 0; i < _bodies.Count; i++)
            {
                for (int j = i + 1; j < _bodies.Count; j++)
                {
                    CollisionContact? contact =
                        CollisionDetector.DetectSphereSphere(
                            _bodies[i],
                            _bodies[j]
                        );

                    if (contact is not null)
                        CollisionResolver.Resolve(contact);
                }
            }
        }

        public void AddPairwiseForce(IPairwiseForce force)
        {
            ArgumentNullException.ThrowIfNull(force);

            if (!_pairwiseForces.Contains(force))
                _pairwiseForces.Add(force);
        }

        public void RemovePairwiseForce(IPairwiseForce force)
        {
            _pairwiseForces.Remove(force);
        }

        private void ApplyPairwiseForces()
        {
            if (_pairwiseForces.Count == 0)
                return;

            for (int i = 0; i < _bodies.Count; i++)
            {
                for (int j = i + 1; j < _bodies.Count; j++)
                {
                    PhysicalBody bodyA = _bodies[i];
                    PhysicalBody bodyB = _bodies[j];

                    foreach (IPairwiseForce interaction in _pairwiseForces)
                    {
                        Force force = interaction.Calculate(bodyA, bodyB);

                        bodyA.ApplyForce(force);
                        bodyB.ApplyForce(-force);
                    }
                }
            }
        }
    }
}
