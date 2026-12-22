using OpenTK.Graphics.OpenGL4;
using PhysicsSimulator.Rendering.Geometry;

namespace PhysicsSimulator.Rendering.Meshes
{
    public sealed class Mesh : IDisposable
    {
        private readonly int _vao;
        private readonly int _vbo;
        private readonly int _vertexCount;

        private readonly PrimitiveType _primitiveType;

        private bool _disposed;

        // Mesh sans normales
        public Mesh(
            float[] vertices,
            PrimitiveType primitiveType = PrimitiveType.Triangles
        )
        {
            ArgumentNullException.ThrowIfNull(vertices);

            if (vertices.Length == 0 || vertices.Length % 3 != 0)
                throw new ArgumentException(
                    "Invalid vertex array.",
                    nameof(vertices)
                );

            _vertexCount = vertices.Length / 3;
            _primitiveType = primitiveType;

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

        // Mesh avec normales
        public Mesh(
            Vertex[] vertices,
            PrimitiveType primitiveType = PrimitiveType.Triangles
        )
        {
            ArgumentNullException.ThrowIfNull(vertices);

            if (vertices.Length == 0)
                throw new ArgumentException(
                    "Invalid vertex array.",
                    nameof(vertices)
                );

            _vertexCount = vertices.Length;
            _primitiveType = primitiveType;

            _vao = GL.GenVertexArray();
            _vbo = GL.GenBuffer();

            GL.BindVertexArray(_vao);
            GL.BindBuffer(BufferTarget.ArrayBuffer, _vbo);

            GL.BufferData(
                BufferTarget.ArrayBuffer,
                vertices.Length * Vertex.SizeInBytes,
                vertices,
                BufferUsageHint.StaticDraw
            );

            // Position
            GL.VertexAttribPointer(
                0,
                3,
                VertexAttribPointerType.Float,
                false,
                Vertex.SizeInBytes,
                0
            );

            GL.EnableVertexAttribArray(0);

            // Normal
            GL.VertexAttribPointer(
                1,
                3,
                VertexAttribPointerType.Float,
                false,
                Vertex.SizeInBytes,
                3 * sizeof(float)
            );

            GL.EnableVertexAttribArray(1);

            // Texture coordinates
            GL.VertexAttribPointer(
                2,
                2,
                VertexAttribPointerType.Float,
                false,
                Vertex.SizeInBytes,
                6 * sizeof(float)
            );

            GL.EnableVertexAttribArray(2);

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