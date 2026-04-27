
namespace advanced_c__1.Models;

internal class Pair<TKey,TValue>
{
    public TKey Key { get; set; } = default!;
    public TValue Value { get; set; } = default!;
    public Pair(TKey key, TValue value)
    {
        Key = key;
        Value = value;
    }
    public override string ToString() => $"[{Key}] = {Value}";

}
