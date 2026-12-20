using OpenTK.Mathematics;

using PhysicsSimulator.Configuration.Models;
using PhysicsSimulator.Configuration.Validation;

using PhysicsSimulator.Engine.Bodies;
using PhysicsSimulator.Engine.Forces;
using PhysicsSimulator.Engine.Integration;
using PhysicsSimulator.Engine.Simulation;

using PhysicsSimulator.Rendering.Geometry;
using PhysicsSimulator.Rendering.Meshes;
using PhysicsSimulator.Rendering.Scene;

using PhysicsSimulator.Units.Scalars;
using PhysicsSimulator.Units.Vectors;
using RenderScene = PhysicsSimulator.Rendering.Scene.Scene;

namespace PhysicsSimulator.Simulation
{
    public static class SimulationFactory
    {
        public static SimulationController Create(
            SimulationConfiguration configuration,
            MeshLibrary meshLibrary
        )
        {
            ArgumentNullException.ThrowIfNull(configuration);
            ArgumentNullException.ThrowIfNull(meshLibrary);

            ConfigurationValidator.Validate(configuration);

            IIntegrator integrator = CreateIntegrator(
                configuration.Simulation.Integrator
            );

            PhysicsWorld world = new(integrator);

            RenderScene scene = new();

            SimulationController controller = new(
                world,
                scene,
                Time.FromSeconds(
                    configuration.Simulation.TimeStep
                )
            );

            controller.TimeScale =
                configuration.Simulation.TimeScale;

            ConfigureEnvironment(
                world,
                configuration.Environment
            );

            foreach (BodyConfiguration body in configuration.Bodies)
            {
                SimulationObject obj = CreateObject(
                    body,
                    meshLibrary
                );

                controller.AddObject(obj);
            }

            if (configuration.Simulation.StartPaused)
            {
                controller.Pause();
            }

            return controller;
        }

        private static IIntegrator CreateIntegrator(
            string name
        )
        {
            return name switch
            {
                "semiImplicitEuler" => new EulerIntegrator(),

                _ => throw new NotSupportedException(
                    $"Integrator '{name}' is not supported."
                )
            };
        }

        private static void ConfigureEnvironment(
            PhysicsWorld world,
            EnvironmentConfiguration environment
        )
        {
            GravityConfiguration gravity =
                environment.Gravity;

            if (!gravity.Enabled)
                return;

            double[] acceleration = gravity.Acceleration;

            world.AddForce(
                new GravityForce(
                    new Acceleration(
                        acceleration[0],
                        acceleration[1],
                        acceleration[2]
                    )
                )
            );
        }

        private static SimulationObject CreateObject(
            BodyConfiguration configuration,
            MeshLibrary meshLibrary
        )
        {
            PhysicalBody body = new(
                Mass.FromKilograms(configuration.Mass),

                new Position(
                    configuration.Position[0],
                    configuration.Position[1],
                    configuration.Position[2]
                ),

                new Velocity(
                    configuration.Velocity[0],
                    configuration.Velocity[1],
                    configuration.Velocity[2]
                )
            );

            RenderObject renderObject = CreateRenderObject(
                configuration,
                meshLibrary
            );

            return new SimulationObject(
                configuration.Id,
                body,
                renderObject
            );
        }

        private static RenderObject CreateRenderObject(
            BodyConfiguration configuration,
            MeshLibrary meshLibrary
        )
        {
            GeometryConfiguration geometry =
                configuration.Geometry;

            Mesh mesh;

            Vector3 scale;

            switch (geometry.Type)
            {
                case "sphere":

                    mesh = meshLibrary.GetOrCreate(
                        "sphere",
                        () => new Mesh(
                            SphereGeometry.Generate(1f, 32, 64)
                        )
                    );

                    scale = new Vector3(
                        (float)geometry.Radius
                    );

                    break;

                case "cube":

                    mesh = meshLibrary.GetOrCreate(
                        "cube",
                        () => new Mesh(
                            CubeGeometry.GenerateWithNormals(1f)
                        )
                    );

                    scale = new Vector3(
                        (float)geometry.Size
                    );

                    break;

                default:

                    throw new NotSupportedException(
                        $"Geometry '{geometry.Type}' " +
                        "is not supported."
                    );
            }

            double[] color =
                configuration.Appearance.Color;

            return new RenderObject(
                configuration.Name,
                mesh
            )
            {
                Scale = scale,

                Color = new Vector3(
                    (float)color[0],
                    (float)color[1],
                    (float)color[2]
                ),

                IsVisible =
                    configuration.Appearance.IsVisible
            };
        }
    }
}
