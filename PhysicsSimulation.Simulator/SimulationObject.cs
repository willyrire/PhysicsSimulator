using OpenTK.Mathematics;
using PhysicsSimulator.Engine.Bodies;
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

        public void Synchronize()
        {
            var position = Body.Position.Meters;

            RenderObject.Position = new Vector3(
                (float)position.X,
                (float)position.Y,
                (float)position.Z
            );
        }
    }
}
