using OpenTK.Graphics.OpenGL4;

namespace PhysicsSimulator.Rendering.Meshes
{
    public sealed class Mesh : IDisposable
    {
        private readonly PrimitiveType _primitiveType;
        private readonly int _vao;
        private readonly int _vbo;

        private readonly int _vertexCount;

        private bool _disposed;

        public Mesh(
            float[] vertices,
            PrimitiveType primitiveType = PrimitiveType.Triangles
        )
        {
            _primitiveType = primitiveType;
            ArgumentNullException.ThrowIfNull(vertices);

            if (vertices.Length == 0 || vertices.Length % 3 != 0)
            {
                throw new ArgumentException(
                    "Vertices must contain XYZ coordinates.",
                    nameof(vertices)
                );
            }

            _vertexCount = vertices.Length / 3;

            _vao = GL.GenVertexArray();
            _vbo = GL.GenBuffer();

            GL.BindVertexArray(_vao);

            GL.BindBuffer(BufferTarget.ArrayBuffer, _vbo);

            GL.BufferData(
                BufferTarget.ArrayBuffer,
                vertices.Length * sizeof(float),
                vertices,
                BufferUsageHint.StaticDraw
            );

            GL.VertexAttribPointer(
                0,
                3,
                VertexAttribPointerType.Float,
                false,
                3 * sizeof(float),
                0
            );

            GL.EnableVertexAttribArray(0);

            GL.BindVertexArray(0);
            GL.BindBuffer(BufferTarget.ArrayBuffer, 0);
        }

        public void Draw()
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            GL.BindVertexArray(_vao);

            GL.DrawArrays(
                _primitiveType,
                0,
                _vertexCount
            );

            GL.BindVertexArray(0);
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            GL.DeleteVertexArray(_vao);
            GL.DeleteBuffer(_vbo);

            _disposed = true;
        }
    }
}