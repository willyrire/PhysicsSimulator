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

            Vertex a = new(
                new Vector3(-h, 0, -h),
                normal,
                new Vector2(0, 0)
            );

            Vertex b = new(
                new Vector3(-h, 0, h),
                normal,
                new Vector2(0, 1)
            );

            Vertex c = new(
                new Vector3(h, 0, h),
                normal,
                new Vector2(1, 1)
            );

            Vertex d = new(
                new Vector3(h, 0, -h),
                normal,
                new Vector2(1, 0)
            );

            return
            [
                a, b, c,
                a, c, d
            ];
        }
    }
}