using StbImageSharp;

namespace PhysicsSimulator.Rendering.Textures
{
    public sealed class TextureManager : IDisposable
    {
        private readonly TextureLoader _loader;

        private readonly Dictionary<string, Texture2D>
            _textures = new(StringComparer.Ordinal);

        private readonly Dictionary<string, Task<ImageResult>>
            _pending = new(StringComparer.Ordinal);

        private readonly Dictionary<string, string>
            _errors = new(StringComparer.Ordinal);

        private readonly CancellationTokenSource
            _cancellation = new();

        private bool _disposed;

        public int Count => _textures.Count;

        public int PendingCount => _pending.Count;

        public TextureManager()
        {
            _loader = new TextureLoader(
                new TextureCache()
            );
        }

        public Texture2D? GetOrRequest(string? url)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            if (string.IsNullOrWhiteSpace(url))
                return null;

            if (_textures.TryGetValue(url, out Texture2D? texture))
                return texture;

            if (_pending.ContainsKey(url) ||
                _errors.ContainsKey(url))
            {
                return null;
            }

            CancellationToken token = _cancellation.Token;

            _pending.Add(
                url,
                Task.Run(
                    () => _loader.LoadAsync(url, token),
                    token
                )
            );

            return null;
        }

        public void Update()
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            foreach (string url in _pending.Keys.ToArray())
            {
                Task<ImageResult> task = _pending[url];

                if (!task.IsCompleted)
                    continue;

                try
                {
                    ImageResult image =
                        task.GetAwaiter().GetResult();

                    Texture2D texture = new(image);

                    _textures.Add(url, texture);
                }
                catch (Exception exception)
                {
                    _errors[url] = exception.Message;
                }
                finally
                {
                    _pending.Remove(url);
                }
            }
        }

        public string? GetError(string url)
        {
            return _errors.TryGetValue(
                url,
                out string? error
            )
                ? error
                : null;
        }

        public void Retry(string url)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            _errors.Remove(url);
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            _cancellation.Cancel();

            foreach (Texture2D texture in _textures.Values)
            {
                texture.Dispose();
            }

            foreach (Task<ImageResult> task in _pending.Values)
            {
                _ = task.ContinueWith(
                    failed => { _ = failed.Exception; },
                    TaskContinuationOptions.OnlyOnFaulted
                );
            }

            _textures.Clear();
            _pending.Clear();
            _errors.Clear();

            _cancellation.Dispose();

            _disposed = true;
        }
    }
}