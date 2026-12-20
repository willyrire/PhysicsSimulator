namespace PhysicsSimulator.Rendering.Meshes
{
    public sealed class MeshLibrary : IDisposable
    {
        private readonly Dictionary<string, Mesh>
            _meshes = new(StringComparer.Ordinal);

        private bool _disposed;

        public int Count => _meshes.Count;

        public Mesh GetOrCreate(
            string key,
            Func<Mesh> factory
        )
        {
            ObjectDisposedException.ThrowIf(
                _disposed, this
            );

            ArgumentException.ThrowIfNullOrWhiteSpace(key);
            ArgumentNullException.ThrowIfNull(factory);

            if (_meshes.TryGetValue(key, out Mesh? mesh))
                return mesh;

            mesh = factory()
                ?? throw new InvalidOperationException(
                    "Mesh factory returned null."
                );

            _meshes.Add(key, mesh);

            return mesh;
        }

        public Mesh Get(string key)
        {
            ObjectDisposedException.ThrowIf(
                _disposed, this
            );

            if (!_meshes.TryGetValue(key, out Mesh? mesh))
            {
                throw new KeyNotFoundException(
                    $"Mesh '{key}' was not found."
                );
            }

            return mesh;
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            foreach (Mesh mesh in _meshes.Values)
            {
                mesh.Dispose();
            }

            _meshes.Clear();

            _disposed = true;
        }
    }
}