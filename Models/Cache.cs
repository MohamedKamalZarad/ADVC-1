

namespace advanced_c__1.Models;

internal  class Cache<TKey, TValue>
{
    private class CacheEntry
    {
        public TValue Value { get; set; } = default!;
        public DateTime ExpiresAt { get; set; }
        public bool IsExpired => DateTime.UtcNow > ExpiresAt;
    }

    private readonly Dictionary<TKey, CacheEntry> _store = new();
    private readonly TimeSpan _defaultTtl;

    public Cache(TimeSpan? defaultTtl = null)
    {
        _defaultTtl = defaultTtl ?? TimeSpan.FromMinutes(5);
    }

    public void Add(TKey key, TValue value, TimeSpan? ttl = null)
    {
        _store[key] = new CacheEntry
        {
            Value = value,
            ExpiresAt = DateTime.UtcNow + (ttl ?? _defaultTtl)
        };
    }

    public TValue Get(TKey key)
    {
        if (_store.TryGetValue(key, out var entry) && !entry.IsExpired)
            return entry.Value;

        Remove(key); 
        return default!;
    }
    public void Remove(TKey key) => _store.Remove(key);

    public bool Contains(TKey key) =>
        _store.TryGetValue(key, out var entry) && !entry.IsExpired;

}