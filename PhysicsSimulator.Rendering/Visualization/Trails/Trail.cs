using OpenTK.Mathematics;

namespace PhysicsSimulator.Rendering.Visualization.Trails;

public sealed class Trail
{
    private readonly Vector3[] _positions;

    private int _nextIndex;
    private int _count;

    public int Capacity => _positions.Length;
    public int Count => _count;

    public Trail(int capacity = 2048)
    {
        if (capacity <= 0)
            throw new ArgumentOutOfRangeException(nameof(capacity));

        _positions = new Vector3[capacity];
    }

    public void Add(Vector3 position)
    {
        _positions[_nextIndex] = position;

        _nextIndex = (_nextIndex + 1) % Capacity;

        if (_count < Capacity)
            _count++;
    }

    public Vector3 GetPosition(int index)
    {
        if (index < 0 || index >= _count)
            throw new ArgumentOutOfRangeException(nameof(index));

        int oldestIndex =
            (_nextIndex - _count + Capacity) % Capacity;

        return _positions[(oldestIndex + index) % Capacity];
    }

    public void Clear()
    {
        _nextIndex = 0;
        _count = 0;
    }
}