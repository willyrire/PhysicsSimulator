using OpenTK.Mathematics;
using PhysicsSimulator.Engine.Bodies;
using PhysicsSimulator.Mathematics;
using PhysicsSimulator.Rendering.Scene;

namespace PhysicsSimulator.Simulation
{
    public sealed class SimulationObject
    {
        public string Id { get; }

        public PhysicalBody Body { get; }

        public RenderObject RenderObject { get; }

        public SimulationObject(
            string id,
            PhysicalBody body,
            RenderObject renderObject
        )
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(id);
            ArgumentNullException.ThrowIfNull(body);
            ArgumentNullException.ThrowIfNull(renderObject);

            Id = id;
            Body = body;
            RenderObject = renderObject;

            Synchronize();
        }

        public void Synchronize(double renderScale = 1.0)
        {
            Vector3D position = Body.Position.Meters;

            RenderObject.Position = new Vector3(
                (float)(position.X * renderScale),
                (float)(position.Y * renderScale),
                (float)(position.Z * renderScale)
            );
        }
    }
}
