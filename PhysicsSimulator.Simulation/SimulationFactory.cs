using OpenTK.Mathematics;
using PhysicsSimulator.Configuration.Models;
using PhysicsSimulator.Configuration.Validation;
using PhysicsSimulator.Engine.Bodies;
using PhysicsSimulator.Engine.Collisions;
using PhysicsSimulator.Engine.Collisions.Colliders;
using PhysicsSimulator.Engine.Fields;
using PhysicsSimulator.Engine.Forces;
using PhysicsSimulator.Engine.Integration;
using PhysicsSimulator.Engine.Simulation;
using PhysicsSimulator.Mathematics;
using PhysicsSimulator.Rendering.Geometry;
using PhysicsSimulator.Rendering.Meshes;
using PhysicsSimulator.Rendering.Scene;
using PhysicsSimulator.Units.Constants;
using PhysicsSimulator.Units.Scalars;
using PhysicsSimulator.Units.Scalars.Electrics;
using PhysicsSimulator.Units.Vectors;
using PhysicsSimulator.Units.Vectors.Electrics;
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

            // Create the shared magnetic field provider.
            var electromagnetism = configuration.Environment.Electromagnetism;

            double[] b = electromagnetism.MagneticField;

            IMagneticField magneticField = new UniformMagneticField(
                new MagneticField(
                    electromagnetism.Enabled
                        ? new Vector3D(b[0], b[1], b[2])
                        : Vector3D.Zero
                )
            );

            IIntegrator integrator = CreateIntegrator(
                configuration.Simulation.Integrator,
                magneticField
            );

            PhysicsWorld world = new(integrator);

            RenderScene scene = new();

            double renderScale = configuration.Simulation.RenderScale;

            SimulationController controller = new(
                world,
                scene,
                Time.FromSeconds(
                    configuration.Simulation.TimeStep
                ),
                renderScale
            );

            controller.TimeScale =
                configuration.Simulation.TimeScale;

            ConfigureEnvironment(
                world,
                configuration.Environment,
                magneticField
            );

            foreach (BodyConfiguration body in configuration.Bodies)
            {
                SimulationObject obj = CreateObject(
                    body,
                    meshLibrary,
                    renderScale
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
            string name,
            IMagneticField magneticField)
        {
            return name switch
            {
                "semiImplicitEuler" => new EulerIntegrator(),
                "boris" => new BorisIntegrator(magneticField),

                _ => throw new NotSupportedException(
                    $"Integrator '{name}' is not supported."
                )
            };
        }

        private static void ConfigureEnvironment(
            PhysicsWorld world,
            EnvironmentConfiguration configuration,
            IMagneticField magneticField)
        {
            /**
             * Si la gravité est activée
             */
            if (configuration.Gravity.Enabled)
            {
                double[] acceleration =
                    configuration.Gravity.Acceleration;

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

            /**
             * Si les forces électrostatiques sont activées
             */
            if (configuration.Electrostatics.Enabled)
            {
                world.AddPairwiseForce(new ElectrostaticForce());
            }

            /**
             * Si les forces d'attraction gravitationnel sont activées
             */
            if (configuration.UniversalGravity.Enabled)
            {
                world.AddPairwiseForce(new GravitationalForce());
            }

            /**
             * Si les forces nucléaires sont activés
             */
            if (configuration.NuclearForce.Enabled)
            {
                world.AddPairwiseForce(new NuclearForce());
            }

            /**
             * Si les forces Électromagnétiques sont activées
             */
            if (configuration.Electromagnetism.Enabled)
            {
                double[] e = configuration.Electromagnetism.ElectricField;

                IElectricField electricField = new UniformElectricField(
                    new ElectricField(
                        new Vector3D(e[0], e[1], e[2])
                    )
                );

                world.AddForce(
                    new LorentzForce(electricField, magneticField)
                );
            }

            foreach (PlaneConfiguration plane in configuration.Planes)
            {
                world.AddStaticPlane(
                    new PlaneCollider(
                        new Vector3D(
                            plane.Normal[0],
                            plane.Normal[1],
                            plane.Normal[2]
                        ),
                        plane.Offset
                    ),
                    new PhysicsMaterial(
                        plane.Material.Restitution,
                        plane.Material.Friction
                    )
                );
            }
        }

        private static SimulationObject CreateObject(
            BodyConfiguration configuration,
            MeshLibrary meshLibrary,
            double renderScale
        )
        {
            var (Mass, ElectricCharge, ParticleType) = ResolvePhysicalProperties(configuration);
            PhysicalBody body = new(
                Mass,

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

            body.SetCharge( ElectricCharge );
            body.SetParticleType( ParticleType );

            if (configuration.Collider is not null)
            {
                ICollider collider = configuration.Collider.Type switch
                {
                    "sphere" => new SphereCollider(
                        Distance.FromMeters(
                            configuration.Collider.Radius
                        )
                    ),

                    _ => throw new NotSupportedException(
                        $"Unsupported collider: {configuration.Collider.Type}"
                    )
                };

                body.SetCollider(collider);
            }

            body.SetMaterial(
                new PhysicsMaterial(
                    configuration.Material.Restitution,
                    configuration.Material.Friction
                )
            );

            RenderObject renderObject = CreateRenderObject(
                configuration,
                meshLibrary,
                renderScale
            );

            return new SimulationObject(
                configuration.Id,
                body,
                renderObject
            );
        }

        private static (Mass mass, ElectricCharge charge, ParticleType particleType) ResolvePhysicalProperties(
            BodyConfiguration configuration
        )
        {
            switch (configuration.ParticleType)
            {
                case "proton":
                    return (
                        PhysicalConstants.ProtonMass,
                        PhysicalConstants.ElementaryCharge,
                        ParticleType.Proton
                    );

                case "electron":
                    return (
                        PhysicalConstants.ElectronMass,
                        -PhysicalConstants.ElementaryCharge,
                        ParticleType.Electron
                    );

                case "neutron":
                    return (
                        PhysicalConstants.NeutronMass,
                        ElectricCharge.Zero,
                        ParticleType.Neutron
                    );

                case null:
                    return (
                        Mass.FromKilograms(configuration.Mass
                            ?? throw new InvalidOperationException("Mass must be defined.")),
                        new ElectricCharge(configuration.Charge ?? 0.0),
                        ParticleType.Custom
                    );

                default:
                    throw new NotSupportedException(
                        $"Unsupported particle type: {configuration.ParticleType}"
                    );
            }
        }

        private static RenderObject CreateRenderObject(
            BodyConfiguration configuration,
            MeshLibrary meshLibrary,
            double renderScale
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
                        (float)(geometry.Radius * renderScale)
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
                        (float)(geometry.Size * renderScale)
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
