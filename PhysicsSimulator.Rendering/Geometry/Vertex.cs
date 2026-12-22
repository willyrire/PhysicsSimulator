using OpenTK.Mathematics;
using System.Runtime.InteropServices;

namespace PhysicsSimulator.Rendering.Geometry
{
    [StructLayout(LayoutKind.Sequential)]
    public readonly struct Vertex
    {
        public Vector3 Position { get; }
        public Vector3 Normal { get; }
        public Vector2 TexCoord { get; }

        public const int SizeInBytes = 8 * sizeof(float);

        public Vertex(Vector3 position, Vector3 normal)
            : this(position, normal, Vector2.Zero)
        {
        }

        public Vertex(
            Vector3 position,
            Vector3 normal,
            Vector2 texCoord
        )
        {
            Position = position;
            Normal = normal;
            TexCoord = texCoord;
        }
    }
}