using OpenTK.Mathematics;

namespace PhysicsSimulator.Rendering.Geometry
{
    public static class SphereGeometry
    {
        public static Vertex[] Generate(
            float radius = 1f,
            int stacks = 32,
            int sectors = 64
        )
        {
            if (!float.IsFinite(radius) || radius <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(radius)
                );

            if (stacks < 3)
                throw new ArgumentOutOfRangeException(
                    nameof(stacks)
                );

            if (sectors < 3)
                throw new ArgumentOutOfRangeException(
                    nameof(sectors)
                );

            List<Vertex> vertices = new();

            float stackStep = MathF.PI / stacks;

            float sectorStep =
                2f * MathF.PI / sectors;

            for (int i = 0; i < stacks; i++)
            {
                float theta1 = i * stackStep;
                float theta2 = (i + 1) * stackStep;

                for (int j = 0; j < sectors; j++)
                {
                    float phi1 = j * sectorStep;
                    float phi2 = (j + 1) * sectorStep;

                    Vertex a = CreateVertex(
                        radius, theta1, phi1
                    );

                    Vertex b = CreateVertex(
                        radius, theta2, phi1
                    );

                    Vertex c = CreateVertex(
                        radius, theta2, phi2
                    );

                    Vertex d = CreateVertex(
                        radius, theta1, phi2
                    );

                    // Éviter les triangles dégénérés
                    // au pôle sud.
                    if (i != stacks - 1)
                    {
                        vertices.Add(a);
                        vertices.Add(c);
                        vertices.Add(b);
                    }

                    // Éviter les triangles dégénérés
                    // au pôle nord.
                    if (i != 0)
                    {
                        vertices.Add(a);
                        vertices.Add(d);
                        vertices.Add(c);
                    }
                }
            }

            return vertices.ToArray();
        }

        private static Vertex CreateVertex(
            float radius,
            float theta,
            float phi
        )
        {
            Vector3 normal = new(
                MathF.Sin(theta) * MathF.Cos(phi),
                MathF.Cos(theta),
                MathF.Sin(theta) * MathF.Sin(phi)
            );

            Vector3 position = normal * radius;

            Vector2 texCoord = new(
                phi / (2f * MathF.PI),
                1f - theta / MathF.PI
            );

            return new Vertex(
                position,
                normal,
                texCoord
            );
        }
    }
}