using OpenTK.Mathematics;

namespace PhysicsSimulator.Rendering.Geometry
{
    public static class PlaneGeometry
    {
        public static Vertex[] Generate(float size = 1f)
        {
            if (!float.IsFinite(size) || size <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(size)
                );

            float h = size / 2f;

            Vector3 normal = Vector3.UnitY;

            Vector3 a = new(-h, 0, -h);
            Vector3 b = new(-h, 0, h);
            Vector3 c = new(h, 0, h);
            Vector3 d = new(h, 0, -h);

            return
            [
                new Vertex(a, normal),
                new Vertex(b, normal),
                new Vertex(c, normal),

                new Vertex(a, normal),
                new Vertex(c, normal),
                new Vertex(d, normal)
            ];
        }
    }
}