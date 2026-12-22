using System.Security.Cryptography;
using System.Text;

namespace PhysicsSimulator.Rendering.Textures
{
    public sealed class TextureCache
    {
        public string DirectoryPath { get; }

        public TextureCache(string? directoryPath = null)
        {
            DirectoryPath = directoryPath ?? Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData
                ),
                "PhysicsSimulator",
                "Textures"
            );

            Directory.CreateDirectory(DirectoryPath);
        }

        public string GetPath(string url)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(url);

            byte[] hash = SHA256.HashData(
                Encoding.UTF8.GetBytes(url)
            );

            string key = Convert.ToHexString(hash);

            return Path.Combine(
                DirectoryPath,
                $"{key}.texture"
            );
        }

        public async Task<byte[]?> ReadAsync(
            string url,
            CancellationToken cancellationToken = default
        )
        {
            string path = GetPath(url);

            if (!File.Exists(path))
                return null;

            return await File.ReadAllBytesAsync(
                path,
                cancellationToken
            );
        }

        public async Task WriteAsync(
            string url,
            byte[] data,
            CancellationToken cancellationToken = default
        )
        {
            string path = GetPath(url);
            string temporaryPath = path + "." + Guid.NewGuid() + ".tmp";

            try
            {
                await File.WriteAllBytesAsync(
                    temporaryPath,
                    data,
                    cancellationToken
                );

                File.Move(temporaryPath, path, true);
            }
            finally
            {
                if (File.Exists(temporaryPath))
                    File.Delete(temporaryPath);
            }
        }
    }
}