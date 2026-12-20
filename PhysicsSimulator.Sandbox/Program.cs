using PhysicsSimulator.Engine.Bodies;
using PhysicsSimulator.Engine.Forces;
using PhysicsSimulator.Engine.Integration;
using PhysicsSimulator.Engine.Simulation;
using PhysicsSimulator.Units.Scalars;
using PhysicsSimulator.Units.Vectors;

// Gravité terrestre
GravityForce gravity = new GravityForce(new Acceleration(0, -9.81, 0));

// Création d'un intégrateur pour simuler le mouvement du corps
IIntegrator integrator = new EulerIntegrator();

Time deltaTime = Time.FromSeconds(0.01); // Intervalle de temps pour chaque étape de simulation

PhysicsWorld world = new PhysicsWorld(
    new EulerIntegrator()
);

PhysicalBody body = new PhysicalBody(
    Mass.FromKilograms(10),
    new Position(0, 100, 0),
    Velocity.Zero
);

world.AddBody(body);

world.AddForce(
    new GravityForce(new Acceleration(0, -9.81, 0))
);

while (body.Position.Meters.Y > 0)
{
    world.Step(deltaTime);
}

Console.WriteLine($"Le corps a atteint le sol. La durée en chute libre a été de : {world.ElapsedTime.Seconds}");