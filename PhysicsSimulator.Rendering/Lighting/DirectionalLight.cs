using OpenTK.Mathematics;

namespace PhysicsSimulator.Rendering.Lighting
{
    public class DirectionalLight
    {
        public Vector3 Direction { get; set; }

        public Vector3 Color { get; set; }
            = Vector3.One;

        public float AmbientIntensity { get; set; }
            = 0.2f;

        public float DiffuseIntensity { get; set; }
            = 0.8f;

        public DirectionalLight(Vector3 direction)
        {
            Direction = direction;
        }
    }
}