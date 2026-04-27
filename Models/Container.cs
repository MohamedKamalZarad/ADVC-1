
// Q2: Write a generic class Container<T> with Add and Get methods

namespace advanced_c__1.Models;

internal class Container<T>
{
    private T _value=default!;

    public void Add(T value)
    {
        _value = value;
    }
    public T Get()
    {
        return _value;
    }
}
