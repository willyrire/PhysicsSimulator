using OpenTK.Mathematics;
using PhysicsSimulator.Rendering.Meshes;

namespace PhysicsSimulator.Rendering.Scene
{
    public class RenderObject
    {
        public Guid Id { get; } = Guid.NewGuid();

        public string Name { get; set; }

        public Mesh Mesh { get; }

        public Vector3 Position { get; set; }
            = Vector3.Zero;

        public Vector3 Rotation { get; set; }
            = Vector3.Zero;

        public Vector3 Scale { get; set; }
            = Vector3.One;

        public Vector3 Color { get; set; }
            = Vector3.One;

        public bool IsVisible { get; set; } = true;

        public RenderObject(string name, Mesh mesh)
        {
            Name = name;
            Mesh = mesh;
        }

        public Matrix4 GetModelMatrix()
        {
            return
                Matrix4.CreateScale(Scale) *
                Matrix4.CreateRotationX(Rotation.X) *
                Matrix4.CreateRotationY(Rotation.Y) *
                Matrix4.CreateRotationZ(Rotation.Z) *
                Matrix4.CreateTranslation(Position);
        }
    }
}