using OpenTK.Mathematics;
using System.Runtime.InteropServices;

namespace PhysicsSimulator.Rendering.Geometry
{
    [StructLayout(LayoutKind.Sequential)]
    public readonly struct Vertex
    {
        public Vector3 Position { get; }
        public Vector3 Normal { get; }

        public const int SizeInBytes = 6 * sizeof(float);

        public Vertex(Vector3 position, Vector3 normal)
        {
            Position = position;
            Normal = normal;
        }
    }
}