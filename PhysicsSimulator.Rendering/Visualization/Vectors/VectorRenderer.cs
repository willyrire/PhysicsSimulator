using OpenTK.Mathematics;
using OpenTK.Graphics.OpenGL4;
using PhysicsSimulator.Rendering.Shaders;

namespace PhysicsSimulator.Rendering.Visualization.Vectors;

public sealed class VectorRenderer : IDisposable
{
    private const int FloatsPerVertex = 6;

    private readonly int _vao;
    private readonly int _vbo;
    private readonly Shader _shader;

    private float[] _vertices;
    private int _vertexCount;
    private int _gpuCapacity;

    private bool _disposed;

    public int ArrowCount =>
        _vertexCount / ArrowGeometry.VertexCount;

    public VectorRenderer(int initialArrowCapacity = 1024)
    {
        if (initialArrowCapacity <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(initialArrowCapacity));

        _vertices = new float[
            initialArrowCapacity *
            ArrowGeometry.VertexCount *
            FloatsPerVertex
        ];

        _shader = new Shader(
            VertexShaderSource,
            FragmentShaderSource
        );

        _vao = GL.GenVertexArray();
        _vbo = GL.GenBuffer();

        GL.BindVertexArray(_vao);
        GL.BindBuffer(BufferTarget.ArrayBuffer, _vbo);

        _gpuCapacity = _vertices.Length;

        GL.BufferData(
            BufferTarget.ArrayBuffer,
            _gpuCapacity * sizeof(float),
            IntPtr.Zero,
            BufferUsageHint.DynamicDraw
        );

        // Position
        GL.VertexAttribPointer(
            0, 3,
            VertexAttribPointerType.Float,
            false,
            FloatsPerVertex * sizeof(float),
            0
        );

        GL.EnableVertexAttribArray(0);

        // Color
        GL.VertexAttribPointer(
            1, 3,
            VertexAttribPointerType.Float,
            false,
            FloatsPerVertex * sizeof(float),
            3 * sizeof(float)
        );

        GL.EnableVertexAttribArray(1);

        GL.BindVertexArray(0);
        GL.BindBuffer(BufferTarget.ArrayBuffer, 0);
    }

    public void Begin()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        _vertexCount = 0;
    }

    public void Add(
        Vector3 origin,
        Vector3 vector,
        Vector3 color)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        Span<Vector3> geometry =
            stackalloc Vector3[ArrowGeometry.VertexCount];

        int count = ArrowGeometry.Generate(
            origin,
            vector,
            geometry
        );

        if (count == 0)
            return;

        EnsureCapacity(_vertexCount + count);

        foreach (Vector3 position in geometry[..count])
        {
            int offset = _vertexCount * FloatsPerVertex;

            _vertices[offset] = position.X;
            _vertices[offset + 1] = position.Y;
            _vertices[offset + 2] = position.Z;

            _vertices[offset + 3] = color.X;
            _vertices[offset + 4] = color.Y;
            _vertices[offset + 5] = color.Z;

            _vertexCount++;
        }
    }

    public void Render(
        Matrix4 view,
        Matrix4 projection)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        if (_vertexCount == 0)
            return;

        GL.GetInteger(
            GetPName.CurrentProgram,
            out int previousProgram
        );

        GL.GetInteger(
            GetPName.VertexArrayBinding,
            out int previousVao
        );

        GL.GetInteger(
            GetPName.ArrayBufferBinding,
            out int previousVbo
        );

        try
        {
            _shader.Use();

            _shader.SetMatrix4("view", view);
            _shader.SetMatrix4("projection", projection);

            GL.BindVertexArray(_vao);
            GL.BindBuffer(BufferTarget.ArrayBuffer, _vbo);

            if (_vertices.Length > _gpuCapacity)
            {
                _gpuCapacity = _vertices.Length;

                GL.BufferData(
                    BufferTarget.ArrayBuffer,
                    _gpuCapacity * sizeof(float),
                    IntPtr.Zero,
                    BufferUsageHint.DynamicDraw
                );
            }

            GL.BufferSubData(
                BufferTarget.ArrayBuffer,
                IntPtr.Zero,
                _vertexCount *
                FloatsPerVertex *
                sizeof(float),
                _vertices
            );

            GL.DrawArrays(
                PrimitiveType.Lines,
                0,
                _vertexCount
            );
        }
        finally
        {
            GL.BindVertexArray(previousVao);

            GL.BindBuffer(
                BufferTarget.ArrayBuffer,
                previousVbo
            );

            GL.UseProgram(previousProgram);
        }
    }

    private void EnsureCapacity(int vertexCount)
    {
        int requiredSize =
            vertexCount * FloatsPerVertex;

        if (requiredSize <= _vertices.Length)
            return;

        Array.Resize(
            ref _vertices,
            Math.Max(requiredSize, _vertices.Length * 2)
        );
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        GL.DeleteBuffer(_vbo);
        GL.DeleteVertexArray(_vao);

        _shader.Dispose();

        _disposed = true;
    }

    private const string VertexShaderSource = """
        #version 330 core

        layout (location = 0) in vec3 aPosition;
        layout (location = 1) in vec3 aColor;

        uniform mat4 view;
        uniform mat4 projection;

        out vec3 vColor;

        void main()
        {
            vColor = aColor;

            gl_Position =
                projection *
                view *
                vec4(aPosition, 1.0);
        }
        """;

    private const string FragmentShaderSource = """
        #version 330 core

        in vec3 vColor;

        out vec4 FragColor;

        void main()
        {
            FragColor = vec4(vColor, 1.0);
        }
        """;
}