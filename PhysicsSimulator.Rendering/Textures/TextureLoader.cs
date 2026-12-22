using StbImageSharp;

namespace PhysicsSimulator.Rendering.Textures
{
    public sealed class TextureLoader
    {
        private static readonly HttpClient Http = new()
        {
            Timeout = TimeSpan.FromSeconds(30)
        };

        private const int MaxDownloadBytes = 32 * 1024 * 1024;

        private const int MaxDimension = 8192;

        private readonly TextureCache _cache;

        public TextureLoader(TextureCache cache)
        {
            ArgumentNullException.ThrowIfNull(cache);

            _cache = cache;
        }

        public async Task<ImageResult> LoadAsync(
            string url,
            CancellationToken cancellationToken = default
        )
        {
            if (!Uri.TryCreate(
                    url,
                    UriKind.Absolute,
                    out Uri? uri
                ) ||
                uri.Scheme != Uri.UriSchemeHttps)
            {
                throw new ArgumentException(
                    "A valid HTTPS texture URL is required.",
                    nameof(url)
                );
            }

            byte[]? data = await _cache.ReadAsync(
                url,
                cancellationToken
            );

            if (data is not null)
            {
                try
                {
                    return Decode(data);
                }
                catch (InvalidDataException)
                {
                    // Invalid cache entry: download again.
                }
            }

            data = await DownloadAsync(
                uri,
                cancellationToken
            );

            ImageResult image = Decode(data);

            await _cache.WriteAsync(
                url,
                data,
                cancellationToken
            );

            return image;
        }

        private static async Task<byte[]> DownloadAsync(
            Uri uri,
            CancellationToken cancellationToken
        )
        {
            using HttpResponseMessage response =
                await Http.GetAsync(
                    uri,
                    HttpCompletionOption.ResponseHeadersRead,
                    cancellationToken
                );

            response.EnsureSuccessStatusCode();

            if (response.Content.Headers.ContentLength
                is > MaxDownloadBytes)
            {
                throw new InvalidDataException(
                    "Texture exceeds the download limit."
                );
            }

            using Stream stream =
                await response.Content.ReadAsStreamAsync(
                    cancellationToken
                );

            using MemoryStream memory = new();

            byte[] buffer = new byte[81920];

            int bytesRead;

            while ((bytesRead = await stream.ReadAsync(
                buffer.AsMemory(),
                cancellationToken
            )) > 0)
            {
                if (memory.Length + bytesRead > MaxDownloadBytes)
                {
                    throw new InvalidDataException(
                        "Texture exceeds the download limit."
                    );
                }

                memory.Write(buffer, 0, bytesRead);
            }

            return memory.ToArray();
        }

        private static ImageResult Decode(byte[] data)
        {
            if (data.Length > MaxDownloadBytes)
                throw new InvalidDataException("Texture is too large.");

            using MemoryStream stream = new(data);

            ImageInfo? info = ImageInfo.FromStream(stream);

            if (info is null ||
                info.Value.Width <= 0 ||
                info.Value.Height <= 0 ||
                info.Value.Width > MaxDimension ||
                info.Value.Height > MaxDimension)
            {
                throw new InvalidDataException(
                    "Invalid texture dimensions."
                );
            }

            stream.Position = 0;

            ImageResult image = ImageResult.FromStream(
                stream,
                ColorComponents.RedGreenBlueAlpha
            );

            FlipVertically(image);

            return image;
        }

        private static void FlipVertically(ImageResult image)
        {
            int stride = image.Width * 4;

            byte[] row = new byte[stride];

            for (int y = 0; y < image.Height / 2; y++)
            {
                int top = y * stride;

                int bottom =
                    (image.Height - 1 - y) * stride;

                Buffer.BlockCopy(
                    image.Data, top,
                    row, 0,
                    stride
                );

                Buffer.BlockCopy(
                    image.Data, bottom,
                    image.Data, top,
                    stride
                );

                Buffer.BlockCopy(
                    row, 0,
                    image.Data, bottom,
                    stride
                );
            }
        }
    }
}