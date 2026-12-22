using OpenTK.Graphics.OpenGL4;
using StbImageSharp;

namespace PhysicsSimulator.Rendering.Textures
{
    public sealed class Texture2D : IDisposable
    {
        public int Handle { get; }

        public int Width { get; }

        public int Height { get; }

        private bool _disposed;

        public Texture2D(ImageResult image)
        {
            ArgumentNullException.ThrowIfNull(image);

            Width = image.Width;
            Height = image.Height;

            Handle = GL.GenTexture();

            try
            {
                Bind();

                GL.TexImage2D(
                    TextureTarget.Texture2D,
                    0,
                    PixelInternalFormat.Rgba8,
                    Width,
                    Height,
                    0,
                    PixelFormat.Rgba,
                    PixelType.UnsignedByte,
                    image.Data
                );

                GL.TexParameter(
                    TextureTarget.Texture2D,
                    TextureParameterName.TextureWrapS,
                    (int)TextureWrapMode.Repeat
                );

                GL.TexParameter(
                    TextureTarget.Texture2D,
                    TextureParameterName.TextureWrapT,
                    (int)TextureWrapMode.ClampToEdge
                );

                GL.TexParameter(
                    TextureTarget.Texture2D,
                    TextureParameterName.TextureMinFilter,
                    (int)TextureMinFilter.LinearMipmapLinear
                );

                GL.TexParameter(
                    TextureTarget.Texture2D,
                    TextureParameterName.TextureMagFilter,
                    (int)TextureMagFilter.Linear
                );

                GL.GenerateMipmap(
                    GenerateMipmapTarget.Texture2D
                );
            }
            catch
            {
                GL.DeleteTexture(Handle);
                throw;
            }
            finally
            {
                GL.BindTexture(TextureTarget.Texture2D, 0);
            }
        }

        public void Bind(
            TextureUnit unit = TextureUnit.Texture0
        )
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            GL.ActiveTexture(unit);

            GL.BindTexture(
                TextureTarget.Texture2D,
                Handle
            );
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            GL.DeleteTexture(Handle);

            _disposed = true;
        }
    }
}