using OpenTK.Mathematics;

namespace PhysicsSimulator.Rendering.Geometry
{
    public static class CubeGeometry
    {
        public static float[] Generate(float size = 1f)
        {
            if (!float.IsFinite(size) || size <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(size)
                );
            }

            float h = size / 2f;

            return new float[]
            {
                // Front (+Z)
                -h, -h,  h,
                 h, -h,  h,
                 h,  h,  h,

                 h,  h,  h,
                -h,  h,  h,
                -h, -h,  h,

                // Back (-Z)
                 h, -h, -h,
                -h, -h, -h,
                -h,  h, -h,

                -h,  h, -h,
                 h,  h, -h,
                 h, -h, -h,

                // Left (-X)
                -h, -h, -h,
                -h, -h,  h,
                -h,  h,  h,

                -h,  h,  h,
                -h,  h, -h,
                -h, -h, -h,

                // Right (+X)
                 h, -h,  h,
                 h, -h, -h,
                 h,  h, -h,

                 h,  h, -h,
                 h,  h,  h,
                 h, -h,  h,

                // Top (+Y)
                -h,  h,  h,
                 h,  h,  h,
                 h,  h, -h,

                 h,  h, -h,
                -h,  h, -h,
                -h,  h,  h,

                // Bottom (-Y)
                -h, -h, -h,
                 h, -h, -h,
                 h, -h,  h,

                 h, -h,  h,
                -h, -h,  h,
                -h, -h, -h
            };
        }
        public static Vertex[] GenerateWithNormals(float size = 1f)
        {
            float[] positions = Generate(size);

            Vertex[] vertices = new Vertex[positions.Length / 3];

            int vertexIndex = 0;

            for (int i = 0; i < positions.Length; i += 9)
            {
                Vector3 a = new Vector3(
                    positions[i],
                    positions[i + 1],
                    positions[i + 2]
                );

                Vector3 b = new Vector3(
                    positions[i + 3],
                    positions[i + 4],
                    positions[i + 5]
                );

                Vector3 c = new Vector3(
                    positions[i + 6],
                    positions[i + 7],
                    positions[i + 8]
                );

                Vector3 u = b - a;
                Vector3 v = c - a;

                Vector3 normal = Vector3.Normalize(
                    Vector3.Cross(u, v)
                );

                vertices[vertexIndex++] = new Vertex(a, normal);
                vertices[vertexIndex++] = new Vertex(b, normal);
                vertices[vertexIndex++] = new Vertex(c, normal);
            }

            return vertices;
        }
    }
}