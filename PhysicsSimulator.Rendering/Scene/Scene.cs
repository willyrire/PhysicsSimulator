namespace PhysicsSimulator.Rendering.Scene
{
    public sealed class Scene
    {
        private readonly Dictionary<Guid, RenderObject>
            _objects = new();

        public IReadOnlyCollection<RenderObject> Objects
            => _objects.Values;

        public int Count => _objects.Count;

        public void AddObject(RenderObject obj)
        {
            ArgumentNullException.ThrowIfNull(obj);

            if (!_objects.TryAdd(obj.Id, obj))
            {
                throw new InvalidOperationException(
                    $"Object '{obj.Id}' already exists."
                );
            }
        }

        public RenderObject GetObject(Guid id)
        {
            if (!_objects.TryGetValue(id, out var obj))
            {
                throw new KeyNotFoundException(
                    $"Object '{id}' was not found."
                );
            }

            return obj;
        }

        public bool Contains(Guid id)
        {
            return _objects.ContainsKey(id);
        }

        public bool RemoveObject(Guid id)
        {
            return _objects.Remove(id);
        }

        public void Clear()
        {
            _objects.Clear();
        }
    }
}