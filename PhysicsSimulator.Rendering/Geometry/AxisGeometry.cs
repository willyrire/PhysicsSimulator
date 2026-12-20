namespace PhysicsSimulator.Rendering.Geometry
{
    public static class AxisGeometry
    {
        public static float[] GenerateX(float length)
        {
            return new float[]
            {
                -length, 0f, 0f,
                 length, 0f, 0f
            };
        }

        public static float[] GenerateY(float length)
        {
            return new float[]
            {
                0f, -length, 0f,
                0f,  length, 0f
            };
        }

        public static float[] GenerateZ(float length)
        {
            return new float[]
            {
                0f, 0f, -length,
                0f, 0f,  length
            };
        }
    }
}