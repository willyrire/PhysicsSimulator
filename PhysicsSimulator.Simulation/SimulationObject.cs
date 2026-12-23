using OpenTK.Mathematics;
using PhysicsSimulator.Engine.Bodies;
using PhysicsSimulator.Mathematics;
using PhysicsSimulator.Rendering.Scene;
using PhysicsSimulator.Rendering.Visualization.Trails;

namespace PhysicsSimulator.Simulation
{
    public sealed class SimulationObject
    {
        public string Id { get; }

        public PhysicalBody Body { get; }

        public Trail Trail { get; } = new(2048);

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
            RenderObject.Position =
                GetRenderPosition(renderScale);

            RenderObject.Orientation =
                GetRenderOrientation();
        }

        public void RecordTrail(double renderScale)
        {
            Trail.Add(GetRenderPosition(renderScale));
        }

        private Vector3 GetRenderPosition(double renderScale)
        {
            Vector3D position = Body.Position.Meters;

            return new Vector3(
                (float)(position.X * renderScale),
                (float)(position.Y * renderScale),
                (float)(position.Z * renderScale)
            );
        }

        private Matrix4 GetRenderOrientation()
        {
            QuaternionD orientation = Body.Orientation;

            Quaternion rotation = new Quaternion(
                (float)orientation.X,
                (float)orientation.Y,
                (float)orientation.Z,
                (float)orientation.W
            );

            return Matrix4.CreateFromQuaternion(rotation);
        }
    }
}