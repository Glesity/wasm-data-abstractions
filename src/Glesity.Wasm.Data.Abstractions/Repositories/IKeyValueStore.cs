namespace Glesity.Wasm.Data.Abstractions;

/// <summary>
/// Defines a synchronous key-value storage contract (e.g., for embedded caches or SQLite KV tables).
/// </summary>
/// <typeparam name="TKey">The key type.</typeparam>
/// <typeparam name="TValue">The value type.</typeparam>
public interface IKeyValueStore<TKey, TValue> where TKey : notnull
{
    /// <summary>
    /// Retrieves the value associated with the specified key.
    /// </summary>
    /// <param name="key">The key to look up.</param>
    /// <returns>The stored value, or <see langword="default"/> if the key does not exist.</returns>
    TValue? Get(TKey key);

    /// <summary>
    /// Stores or overwrites a value for the specified key.
    /// </summary>
    /// <param name="key">The key to write.</param>
    /// <param name="value">The value to store.</param>
    void Set(TKey key, TValue value);

    /// <summary>
    /// Stores or overwrites a value for the specified key with an optional expiration duration.
    /// </summary>
    /// <param name="key">The key to write.</param>
    /// <param name="value">The value to store.</param>
    /// <param name="ttl">Optional time-to-live after which the entry expires.</param>
#if NETSTANDARD2_0
    void Set(TKey key, TValue value, TimeSpan? ttl);
#else
    void Set(TKey key, TValue value, TimeSpan? ttl) => Set(key, value);
#endif

    /// <summary>
    /// Removes the entry associated with the specified key.
    /// </summary>
    /// <param name="key">The key to delete.</param>
    /// <returns><see langword="true"/> if the key existed and was removed; otherwise, <see langword="false"/>.</returns>
    bool Delete(TKey key);

    /// <summary>
    /// Checks whether the specified key exists in the store.
    /// </summary>
    /// <param name="key">The key to check.</param>
    /// <returns><see langword="true"/> if the key exists; otherwise, <see langword="false"/>.</returns>
    bool Exists(TKey key);

    /// <summary>
    /// Retrieves values for multiple keys in a single batch operation.
    /// </summary>
    /// <param name="keys">The keys to look up.</param>
    /// <returns>A dictionary mapping existing keys to their corresponding values.</returns>
#if NETSTANDARD2_0
    Dictionary<TKey, TValue> GetMany(IEnumerable<TKey> keys);
#else
    Dictionary<TKey, TValue> GetMany(IEnumerable<TKey> keys)
    {
        var result = new Dictionary<TKey, TValue>();
        foreach (var key in keys)
        {
            if (Exists(key) && Get(key) is { } val)
                result[key] = val;
        }
        return result;
    }
#endif

    /// <summary>
    /// Stores or overwrites multiple key-value pairs in a single batch operation.
    /// </summary>
    /// <param name="entries">The key-value pairs to write.</param>
    /// <param name="ttl">Optional time-to-live applied to all written entries.</param>
#if NETSTANDARD2_0
    void SetMany(IEnumerable<KeyValuePair<TKey, TValue>> entries, TimeSpan? ttl = null);
#else
    void SetMany(IEnumerable<KeyValuePair<TKey, TValue>> entries, TimeSpan? ttl = null)
    {
        foreach (var entry in entries)
            Set(entry.Key, entry.Value, ttl);
    }
#endif

    /// <summary>
    /// Deletes multiple keys in a single batch operation and returns the number of removed entries.
    /// </summary>
    /// <param name="keys">The keys to remove.</param>
    /// <returns>The count of keys that were deleted.</returns>
#if NETSTANDARD2_0
    int DeleteMany(IEnumerable<TKey> keys);
#else
    int DeleteMany(IEnumerable<TKey> keys)
    {
        var count = 0;
        foreach (var key in keys)
        {
            if (Delete(key))
                count++;
        }
        return count;
    }
#endif
}