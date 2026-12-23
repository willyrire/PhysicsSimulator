using OpenTK.Mathematics;
using PhysicsSimulator.Mathematics;

using PhysicsSimulator.Configuration.Models;
using PhysicsSimulator.Configuration.Validation;

using PhysicsSimulator.Engine.Bodies;
using PhysicsSimulator.Engine.Fields;
using PhysicsSimulator.Engine.Forces;
using PhysicsSimulator.Engine.Inertia;
using PhysicsSimulator.Engine.Simulation;
using PhysicsSimulator.Engine.Collisions;
using PhysicsSimulator.Engine.Integration;
using PhysicsSimulator.Engine.Collisions.Colliders;

using PhysicsSimulator.Rendering.Scene;
using PhysicsSimulator.Rendering.Meshes;
using PhysicsSimulator.Rendering.Geometry;

using PhysicsSimulator.Units.Scalars;
using PhysicsSimulator.Units.Vectors;
using PhysicsSimulator.Units.Tensors;
using PhysicsSimulator.Units.Constants;
using PhysicsSimulator.Units.Vectors.Electrics;
using PhysicsSimulator.Units.Vectors.Rotations;
using PhysicsSimulator.Units.Scalars.Electrics;

using RenderScene = PhysicsSimulator.Rendering.Scene.Scene;


namespace PhysicsSimulator.Simulation;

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
            magneticField,
            scene,
            meshLibrary,
            renderScale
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
        IMagneticField magneticField,
        RenderScene scene,
        MeshLibrary meshLibrary,
        double renderScale)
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
            PlaneCollider collider = new(
                new Vector3D(plane.Normal[0], plane.Normal[1], plane.Normal[2]),
                plane.Offset
            );

            world.AddStaticPlane(collider, new PhysicsMaterial(
                plane.Material.Restitution, plane.Material.Friction));

            if (plane.Appearance.IsVisible)
                scene.AddObject(CreatePlaneRenderObject(plane, collider, meshLibrary, renderScale));
        }
    }

    private static void ConfigureRotation(
        PhysicalBody body,
        BodyConfiguration configuration
    )
    {
        RotationConfiguration? rotation = configuration.Rotation;

        if (rotation is null)
            return;

        double[] q = rotation.Orientation;

        body.SetOrientation(
            new QuaternionD(q[0], q[1], q[2], q[3])
        );

        if (!rotation.Enabled)
            return;

        InertiaTensor tensor = configuration.Geometry.Type switch
        {
            "sphere" => InertiaTensorFactory.SolidSphere(
                body.Mass,
                Distance.FromMeters(configuration.Geometry.Radius)
            ),

            "cube" => InertiaTensorFactory.SolidCube(
                body.Mass,
                Distance.FromMeters(configuration.Geometry.Size)
            ),

            _ => throw new NotSupportedException(
                $"Rotation is not supported for geometry " +
                $"'{configuration.Geometry.Type}'."
            )
        };

        body.SetInertiaTensor(tensor);

        double[] omega = rotation.AngularVelocity;

        body.SetAngularVelocity(
            new AngularVelocity(
                new Vector3D(omega[0], omega[1], omega[2])
            )
        );
    }

    private static RenderObject CreatePlaneRenderObject(
        PlaneConfiguration configuration,
        PlaneCollider collider,
        MeshLibrary meshLibrary,
        double renderScale)
    {
        Mesh mesh = meshLibrary.GetOrCreate("plane",
            () => new Mesh(PlaneGeometry.Generate(1f)));
        Vector3D normal = collider.Normal;
        Vector3D center = normal * collider.Offset;
        double[] color = configuration.Appearance.Color;

        return new RenderObject(configuration.Id, mesh)
        {
            Position = new Vector3((float)(center.X * renderScale),
                (float)(center.Y * renderScale), (float)(center.Z * renderScale)),
            Orientation = PlaneOrientation.FromNormal(new Vector3(
                (float)normal.X, (float)normal.Y, (float)normal.Z)),
            Scale = new Vector3((float)(configuration.Appearance.Size * renderScale)),
            Color = new Vector3((float)color[0], (float)color[1], (float)color[2]),
            TextureUrl = configuration.Appearance.TextureUrl,
            IsVisible = configuration.Appearance.IsVisible
        };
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

        body.SetCharge(ElectricCharge);
        body.SetParticleType(ParticleType);
        ConfigureRotation(body, configuration);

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
                    (float)(
                        geometry.Radius *
                        renderScale *
                        configuration.Appearance.ScaleMultiplier
                    )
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
                    (float)(
                        geometry.Size *
                        renderScale *
                        configuration.Appearance.ScaleMultiplier
                    )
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
            TextureUrl = configuration.Appearance.TextureUrl,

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
