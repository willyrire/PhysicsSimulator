using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace PhysicsSimulator.Rendering.Visualization.Trails;

public sealed class TrailRenderer : IDisposable
{
    private readonly int _vao;
    private readonly int _vbo;
    private readonly int _program;

    private readonly int _viewLocation;
    private readonly int _projectionLocation;
    private readonly int _colorLocation;

    private float[] _vertices;

    private bool _disposed;

    public TrailRenderer(int initialCapacity = 2048)
    {
        if (initialCapacity <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(initialCapacity));

        _vertices = new float[initialCapacity * 4];

        _program = CreateProgram();

        _viewLocation = GL.GetUniformLocation(_program, "uView");
        _projectionLocation = GL.GetUniformLocation(
            _program, "uProjection");
        _colorLocation = GL.GetUniformLocation(_program, "uColor");

        _vao = GL.GenVertexArray();
        _vbo = GL.GenBuffer();

        GL.BindVertexArray(_vao);
        GL.BindBuffer(BufferTarget.ArrayBuffer, _vbo);

        GL.BufferData(
            BufferTarget.ArrayBuffer,
            _vertices.Length * sizeof(float),
            IntPtr.Zero,
            BufferUsageHint.DynamicDraw
        );

        // Position: X, Y, Z
        GL.VertexAttribPointer(
            0, 3, VertexAttribPointerType.Float,
            false, 4 * sizeof(float), 0
        );

        GL.EnableVertexAttribArray(0);

        // Opacity
        GL.VertexAttribPointer(
            1, 1, VertexAttribPointerType.Float,
            false, 4 * sizeof(float), 3 * sizeof(float)
        );

        GL.EnableVertexAttribArray(1);

        GL.BindVertexArray(0);
        GL.BindBuffer(BufferTarget.ArrayBuffer, 0);
    }

    public void Render(
        Trail trail,
        Vector3 color,
        Matrix4 view,
        Matrix4 projection)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        ArgumentNullException.ThrowIfNull(trail);

        if (trail.Count < 2)
            return;

        EnsureCapacity(trail.Count);

        for (int i = 0; i < trail.Count; i++)
        {
            Vector3 position = trail.GetPosition(i);

            int offset = i * 4;

            _vertices[offset] = position.X;
            _vertices[offset + 1] = position.Y;
            _vertices[offset + 2] = position.Z;

            // Older positions are more transparent.
            _vertices[offset + 3] =
                (float)i / (trail.Count - 1);
        }

        GL.GetInteger(GetPName.CurrentProgram, out int oldProgram);
        GL.GetInteger(GetPName.VertexArrayBinding, out int oldVao);
        GL.GetInteger(GetPName.ArrayBufferBinding, out int oldVbo);

        GL.GetInteger(GetPName.BlendSrcRgb, out int oldSrcRgb);
        GL.GetInteger(GetPName.BlendDstRgb, out int oldDstRgb);
        GL.GetInteger(GetPName.BlendSrcAlpha, out int oldSrcAlpha);
        GL.GetInteger(GetPName.BlendDstAlpha, out int oldDstAlpha);

        bool blendingEnabled = GL.IsEnabled(EnableCap.Blend);

        GL.GetBoolean(
            GetPName.DepthWritemask,
            out bool depthWriteEnabled
        );

        GL.UseProgram(_program);

        GL.UniformMatrix4(_viewLocation, false, ref view);
        GL.UniformMatrix4(
            _projectionLocation, false, ref projection);
        GL.Uniform3(_colorLocation, color);

        GL.BindVertexArray(_vao);
        GL.BindBuffer(BufferTarget.ArrayBuffer, _vbo);

        GL.BufferSubData(
            BufferTarget.ArrayBuffer,
            IntPtr.Zero,
            trail.Count * 4 * sizeof(float),
            _vertices
        );

        GL.Enable(EnableCap.Blend);

        GL.BlendFunc(
            BlendingFactor.SrcAlpha,
            BlendingFactor.OneMinusSrcAlpha
        );

        GL.DepthMask(false);

        GL.DrawArrays(
            PrimitiveType.LineStrip,
            0,
            trail.Count
        );

        // Restore OpenGL state.
        GL.DepthMask(depthWriteEnabled);

        GL.BlendFuncSeparate(
            (BlendingFactorSrc)oldSrcRgb,
            (BlendingFactorDest)oldDstRgb,
            (BlendingFactorSrc)oldSrcAlpha,
            (BlendingFactorDest)oldDstAlpha
        );

        if (!blendingEnabled)
            GL.Disable(EnableCap.Blend);

        GL.BindVertexArray(oldVao);
        GL.BindBuffer(BufferTarget.ArrayBuffer, oldVbo);
        GL.UseProgram(oldProgram);
    }

    private void EnsureCapacity(int pointCount)
    {
        int requiredSize = pointCount * 4;

        if (requiredSize <= _vertices.Length)
            return;

        int newSize = Math.Max(
            requiredSize,
            _vertices.Length * 2
        );

        Array.Resize(ref _vertices, newSize);

        GL.GetInteger(
            GetPName.ArrayBufferBinding,
            out int previousBuffer
        );

        GL.BindBuffer(BufferTarget.ArrayBuffer, _vbo);

        GL.BufferData(
            BufferTarget.ArrayBuffer,
            newSize * sizeof(float),
            IntPtr.Zero,
            BufferUsageHint.DynamicDraw
        );

        GL.BindBuffer(
            BufferTarget.ArrayBuffer,
            previousBuffer
        );
    }

    private static int CompileShader(
        ShaderType type,
        string source)
    {
        int shader = GL.CreateShader(type);

        GL.ShaderSource(shader, source);
        GL.CompileShader(shader);

        GL.GetShader(
            shader,
            ShaderParameter.CompileStatus,
            out int success
        );

        if (success == 0)
        {
            string log = GL.GetShaderInfoLog(shader);
            GL.DeleteShader(shader);

            throw new InvalidOperationException(log);
        }

        return shader;
    }

    private static int CreateProgram()
    {
        int vertexShader = CompileShader(
            ShaderType.VertexShader,
            VertexShaderSource
        );

        int fragmentShader = 0;
        int program = 0;

        try
        {
            fragmentShader = CompileShader(
                ShaderType.FragmentShader,
                FragmentShaderSource
            );

            program = GL.CreateProgram();

            GL.AttachShader(program, vertexShader);
            GL.AttachShader(program, fragmentShader);
            GL.LinkProgram(program);

            GL.GetProgram(
                program,
                GetProgramParameterName.LinkStatus,
                out int success
            );

            if (success == 0)
                throw new InvalidOperationException(
                    GL.GetProgramInfoLog(program));

            return program;
        }
        catch
        {
            if (program != 0)
                GL.DeleteProgram(program);

            throw;
        }
        finally
        {
            GL.DeleteShader(vertexShader);

            if (fragmentShader != 0)
                GL.DeleteShader(fragmentShader);
        }
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        GL.DeleteBuffer(_vbo);
        GL.DeleteVertexArray(_vao);
        GL.DeleteProgram(_program);

        _disposed = true;
    }

    private const string VertexShaderSource = """
        #version 330 core

        layout (location = 0) in vec3 aPosition;
        layout (location = 1) in float aOpacity;

        uniform mat4 uView;
        uniform mat4 uProjection;

        out float vOpacity;

        void main()
        {
            vOpacity = aOpacity;

            gl_Position =
                uProjection *
                uView *
                vec4(aPosition, 1.0);
        }
        """;

    private const string FragmentShaderSource = """
        #version 330 core

        in float vOpacity;

        uniform vec3 uColor;

        out vec4 FragColor;

        void main()
        {
            FragColor = vec4(uColor, vOpacity);
        }
        """;
}