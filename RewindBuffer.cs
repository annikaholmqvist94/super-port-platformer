public class RewindBuffer<T>
{
    private readonly T[] _items;
    private int _next;
    private int _count;

    public RewindBuffer(int capacity)
    {
        _items = new T[capacity];
    }

    public void Push(T item)
    {
        _items[_next] = item;
        _next = (_next + 1) % _items.Length;

        if (_count < _items.Length)
            _count++;
    }

    public bool TryPop(out T item)
    {
        if (_count == 0)
        {
            item = default;
            return false;
        }

        _next = (_next - 1 + _items.Length) % _items.Length;
        _count--;

        item = _items[_next];
        return true;
    }
}
