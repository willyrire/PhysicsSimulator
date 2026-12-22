using OpenTK.Mathematics;

namespace PhysicsSimulator.Rendering.Geometry
{
    public static class PlaneOrientation
    {
        public static Matrix4 FromNormal(Vector3 normal)
        {
            normal = Vector3.Normalize(normal);

            float dot = Math.Clamp(
                Vector3.Dot(Vector3.UnitY, normal),
                -1f,
                1f
            );

            if (dot >= 1f - 1e-7f)
                return Matrix4.Identity;

            if (dot <= -1f + 1e-7f)
                return Matrix4.CreateRotationX(MathF.PI);

            Vector3 axis = Vector3.Normalize(
                Vector3.Cross(Vector3.UnitY, normal)
            );

            float angle = MathF.Acos(dot);

            return Matrix4.CreateFromAxisAngle(
                axis,
                angle
            );
        }
    }
}