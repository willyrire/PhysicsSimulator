using PhysicsSimulator.Engine.Bodies;
using PhysicsSimulator.Engine.Forces;
using PhysicsSimulator.Engine.Integration;
using PhysicsSimulator.Units.Scalars;
using PhysicsSimulator.Units.Vectors;

// Création d'un corps avec une masse de 10 kg
PhysicalBody body = new PhysicalBody(
    Mass.FromKilograms(10),
    new Position(0, 100, 0),
    Velocity.Zero
);

// Gravité terrestre

GravityForce gravity = new GravityForce(new Acceleration(0, -9.81, 0));

// Création d'un intégrateur pour simuler le mouvement du corps
IIntegrator integrator = new EulerIntegrator();

Time deltaTime = Time.FromSeconds(0.01); // Intervalle de temps pour chaque étape de simulation

double elapsedTime = 0;

while (body.Position.Meters.Y > 0)
{
    body.ClearForces();

    body.ApplyForce(gravity.Calculate(body));

    integrator.Integrate(body, deltaTime);

    elapsedTime += deltaTime.Seconds;

    Console.WriteLine(
        $"t: {elapsedTime:F2} s | " +
        $"Y: {body.Position.Meters.Y:F3} m | " +
        $"Vy: {body.Velocity.MetersPerSecond.Y:F3} m/s"
    );
}

Console.WriteLine("Le corps a atteint le sol.");