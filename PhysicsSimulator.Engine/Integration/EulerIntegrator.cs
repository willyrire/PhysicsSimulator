using PhysicsSimulator.Engine.Bodies;
using PhysicsSimulator.Units.Vectors;
using PhysicsSimulator.Units.Scalars;

namespace PhysicsSimulator.Engine.Integration
{
    public class EulerIntegrator : IIntegrator
    {
        public void Integrate(PhysicalBody body, Time deltaTime)
        {
            ArgumentNullException.ThrowIfNull(body);

            if (deltaTime.Seconds == 0)
            {
                return;
            }

            // 1. Calculer la nouvelle vitesse
            Velocity velocity = body.Velocity + (body.Acceleration * deltaTime);

            // 3. Calculer la nouvelle position
            Position position = body.Position + (velocity * deltaTime);

            // 4. Appliquer la nouvelle position
            body.SetPosition(position);
            body.SetVelocity(velocity);
        }
    }
}