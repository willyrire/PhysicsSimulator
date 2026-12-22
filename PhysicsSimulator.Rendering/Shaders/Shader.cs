using OpenTK.Mathematics;
using OpenTK.Graphics.OpenGL4;
namespace PhysicsSimulator.Rendering.Shaders
{
    public sealed class Shader : IDisposable
    {
        public int Handle { get; }

        private bool _disposed;

        public Shader(string vertexSource, string fragmentSource)
        {
            int vertexShader = Compile(
                ShaderType.VertexShader,
                vertexSource
            );

            int fragmentShader = 0;
            int program = 0;

            try
            {
                fragmentShader = Compile(
                    ShaderType.FragmentShader,
                    fragmentSource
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
                {
                    throw new InvalidOperationException(
                        GL.GetProgramInfoLog(program)
                    );
                }

                Handle = program;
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

        private static int Compile(
            ShaderType type,
            string source
        )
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
                string error = GL.GetShaderInfoLog(shader);

                GL.DeleteShader(shader);

                throw new InvalidOperationException(error);
            }

            return shader;
        }

        public void Use()
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            GL.UseProgram(Handle);
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            GL.DeleteProgram(Handle);

            _disposed = true;
        }

        public void SetMatrix4(string name, Matrix4 matrix)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            int location = GL.GetUniformLocation(Handle, name);

            if (location == -1)
            {
                throw new ArgumentException(
                    $"Uniform '{name}' was not found.",
                    nameof(name)
                );
            }

            GL.UniformMatrix4(location, false, ref matrix);
        }

        public void SetVector3(string name, Vector3 value)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            int location = GL.GetUniformLocation(Handle, name);

            if (location == -1)
            {
                throw new ArgumentException(
                    $"Uniform '{name}' was not found.",
                    nameof(name)
                );
            }

            GL.Uniform3(location, value.X, value.Y, value.Z);
        }

        public void SetFloat(string name, float value)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            int location = GL.GetUniformLocation(Handle, name);

            if (location == -1)
            {
                throw new ArgumentException(
                    $"Uniform '{name}' was not found.",
                    nameof(name)
                );
            }

            GL.Uniform1(location, value);
        }

        public void SetInt(string name, int value)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            int location = GL.GetUniformLocation(Handle, name);

            if (location == -1)
            {
                throw new ArgumentException(
                    $"Uniform '{name}' was not found.",
                    nameof(name)
                );
            }

            GL.Uniform1(location, value);
        }
    }
}