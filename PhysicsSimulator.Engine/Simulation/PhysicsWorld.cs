using PhysicsSimulator.Engine.Bodies;
using PhysicsSimulator.Engine.Forces;
using PhysicsSimulator.Engine.Integration;
using PhysicsSimulator.Units.Scalars;   

namespace PhysicsSimulator.Engine.Simulation
{
    public class PhysicsWorld
    {
        public Time ElapsedTime { get; private set; } = Time.FromSeconds(0);
        private readonly List<PhysicalBody> _bodies = new();
        private readonly List<IForce> _forces = new();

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
            {
                return;
            }

            // 1. Réinitialiser toutes les forces
            foreach (PhysicalBody body in _bodies)
            {
                body.ClearForces();
            }

            // 2. Calculer toutes les forces
            foreach (PhysicalBody body in _bodies)
            {
                foreach (IForce force in _forces)
                {
                    body.ApplyForce(force.Calculate(body));
                }
            }

            // 3. Intégrer tous les corps
            foreach (PhysicalBody body in _bodies)
            {
                _integrator.Integrate(body, deltaTime);
            }

            ElapsedTime = Time.FromSeconds(ElapsedTime.Seconds + deltaTime.Seconds);
        }
    }
}
