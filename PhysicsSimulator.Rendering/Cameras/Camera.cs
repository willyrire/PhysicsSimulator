using OpenTK.Mathematics;

namespace PhysicsSimulator.Rendering.Cameras
{
    public class Camera
    {
        public Vector3 Position { get; set; }

        public Vector3 Front { get; private set; }
            = -Vector3.UnitZ;

        public Vector3 Right { get; private set; }
            = Vector3.UnitX;

        public Vector3 Up { get; private set; }
            = Vector3.UnitY;

        public float Yaw { get; private set; } = -90f;
        public float Pitch { get; private set; } = 0f;

        public float FieldOfView { get; set; } = 60f;

        public float NearPlane { get; set; } = 0.1f;
        public float FarPlane { get; set; } = 1000f;

        public float MovementSpeed { get; set; } = 5f;
        public float MouseSensitivity { get; set; } = 0.15f;

        public Camera(Vector3 position)
        {
            Position = position;

            UpdateVectors();
        }

        public void Rotate(float deltaX, float deltaY)
        {
            Yaw += deltaX * MouseSensitivity;
            Pitch -= deltaY * MouseSensitivity;

            Pitch = Math.Clamp(Pitch, -89f, 89f);

            UpdateVectors();
        }

        private void UpdateVectors()
        {
            float yaw = MathHelper.DegreesToRadians(Yaw);
            float pitch = MathHelper.DegreesToRadians(Pitch);

            Vector3 front = new Vector3(
                MathF.Cos(yaw) * MathF.Cos(pitch),
                MathF.Sin(pitch),
                MathF.Sin(yaw) * MathF.Cos(pitch)
            );

            Front = Vector3.Normalize(front);

            Right = Vector3.Normalize(
                Vector3.Cross(Front, Vector3.UnitY)
            );

            Up = Vector3.Normalize(
                Vector3.Cross(Right, Front)
            );
        }

        public Matrix4 GetViewMatrix()
        {
            return Matrix4.LookAt(
                Position,
                Position + Front,
                Up
            );
        }

        public Matrix4 GetProjectionMatrix(float aspectRatio)
        {
            return Matrix4.CreatePerspectiveFieldOfView(
                MathHelper.DegreesToRadians(FieldOfView),
                aspectRatio,
                NearPlane,
                FarPlane
            );
        }
    }
}