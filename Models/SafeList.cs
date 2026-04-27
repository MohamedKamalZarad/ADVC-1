
namespace advanced_c__1.Models;

internal class SafeList<T>
{
    private List<T> _values = new();

    public void Add(T item) => _values.Add(item);
    public int Count => _values.Count;

    public T Get(int index)
    {
        if (index < 0 || index >= _values.Count)
            return default!;
        return _values[index];
    }

}
