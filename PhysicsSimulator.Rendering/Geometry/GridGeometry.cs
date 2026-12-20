namespace PhysicsSimulator.Rendering.Geometry
{
    public static class GridGeometry
    {
        public static float[] Generate(
            int halfSize = 50,
            float spacing = 1f
        )
        {
            if (halfSize <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(halfSize)
                );

            if (!float.IsFinite(spacing) || spacing <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(spacing)
                );

            List<float> vertices = new();

            float extent = halfSize * spacing;

            for (int i = -halfSize; i <= halfSize; i++)
            {
                // Les axes centraux seront dessinés séparément.
                if (i == 0)
                    continue;

                float coordinate = i * spacing;

                // Ligne parallèle à Z
                vertices.AddRange(new float[]
                {
                    coordinate, 0f, -extent,
                    coordinate, 0f,  extent
                });

                // Ligne parallèle à X
                vertices.AddRange(new float[]
                {
                    -extent, 0f, coordinate,
                     extent, 0f, coordinate
                });
            }

            return vertices.ToArray();
        }
    }
}