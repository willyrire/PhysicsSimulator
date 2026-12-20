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
    }
}