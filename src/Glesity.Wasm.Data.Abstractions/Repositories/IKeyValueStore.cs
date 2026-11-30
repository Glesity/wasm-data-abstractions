namespace Glesity.Wasm.Data.Abstractions;

/// <summary>
/// Unified key-value store contract supporting both synchronous and asynchronous operations with optional TTL.
/// </summary>
/// <typeparam name="TKey">The non-null key type.</typeparam>
/// <typeparam name="TValue">The stored value type.</typeparam>
public interface IKeyValueStore<TKey, TValue>
    where TKey : notnull
{
    /// <summary>Synchronously retrieves the value associated with <paramref name="key"/>.</summary>
    /// <param name="key">The entry key.</param>
    /// <returns>The stored value, or <see langword="default"/> if not found or expired.</returns>
    TValue? Get(TKey key);

    /// <summary>Synchronously sets <paramref name="value"/> under <paramref name="key"/> with an optional expiration <paramref name="ttl"/>.</summary>
    /// <param name="key">The entry key.</param>
    /// <param name="value">The value to store.</param>
    /// <param name="ttl">Optional time-to-live after which the entry expires.</param>
    void Set(TKey key, TValue value, TimeSpan? ttl = null);

    /// <summary>Synchronously deletes the entry for <paramref name="key"/>.</summary>
    /// <param name="key">The entry key.</param>
    /// <returns><see langword="true"/> if the entry existed and was deleted; otherwise, <see langword="false"/>.</returns>
    bool Delete(TKey key);

    /// <summary>Synchronously checks whether <paramref name="key"/> exists in the store.</summary>
    /// <param name="key">The entry key.</param>
    /// <returns><see langword="true"/> if the entry exists and has not expired; otherwise, <see langword="false"/>.</returns>
    bool Exists(TKey key);

#if NETSTANDARD2_0
    /// <summary>Synchronously retrieves multiple entries by their keys.</summary>
    Dictionary<TKey, TValue> GetMany(IEnumerable<TKey> keys);

    /// <summary>Synchronously sets multiple key-value entries with an optional expiration <paramref name="ttl"/>.</summary>
    void SetMany(IEnumerable<KeyValuePair<TKey, TValue>> entries, TimeSpan? ttl = null);

    /// <summary>Synchronously deletes multiple entries by their keys and returns the number of removed items.</summary>
    int DeleteMany(IEnumerable<TKey> keys);

    /// <summary>Asynchronously retrieves the value associated with <paramref name="key"/>.</summary>
    ValueTask<TValue?> GetAsync(TKey key, CancellationToken cancellationToken = default);

    /// <summary>Asynchronously sets <paramref name="value"/> under <paramref name="key"/> with an optional expiration <paramref name="ttl"/>.</summary>
    ValueTask SetAsync(TKey key, TValue value, TimeSpan? ttl = null, CancellationToken cancellationToken = default);

    /// <summary>Asynchronously deletes the entry for <paramref name="key"/>.</summary>
    ValueTask<bool> DeleteAsync(TKey key, CancellationToken cancellationToken = default);

    /// <summary>Asynchronously checks whether <paramref name="key"/> exists in the store.</summary>
    ValueTask<bool> ExistsAsync(TKey key, CancellationToken cancellationToken = default);

    /// <summary>Asynchronously retrieves multiple entries by their keys.</summary>
    ValueTask<Dictionary<TKey, TValue>> GetManyAsync(IEnumerable<TKey> keys, CancellationToken cancellationToken = default);

    /// <summary>Asynchronously sets multiple key-value entries with an optional expiration <paramref name="ttl"/>.</summary>
    ValueTask SetManyAsync(IEnumerable<KeyValuePair<TKey, TValue>> entries, TimeSpan? ttl = null, CancellationToken cancellationToken = default);

    /// <summary>Asynchronously deletes multiple entries by their keys and returns the number of removed items.</summary>
    ValueTask<int> DeleteManyAsync(IEnumerable<TKey> keys, CancellationToken cancellationToken = default);
#else
    /// <summary>Synchronously retrieves multiple entries by their keys.</summary>
    /// <param name="keys">The keys to look up.</param>
    /// <returns>A dictionary containing all found key-value pairs.</returns>
    Dictionary<TKey, TValue> GetMany(IEnumerable<TKey> keys)
    {
        var result = new Dictionary<TKey, TValue>();
        foreach (var key in keys)
        {
            if (!Exists(key))
                continue;

            var val = Get(key);
            if (val is not null)
                result[key] = val;
        }
        return result;
    }

    /// <summary>Synchronously sets multiple key-value entries with an optional expiration <paramref name="ttl"/>.</summary>
    /// <param name="entries">The key-value pairs to store.</param>
    /// <param name="ttl">Optional time-to-live for all entries.</param>
    void SetMany(IEnumerable<KeyValuePair<TKey, TValue>> entries, TimeSpan? ttl = null)
    {
        foreach (var kv in entries)
            Set(kv.Key, kv.Value, ttl);
    }

    /// <summary>Synchronously deletes multiple entries by their keys and returns the number of removed items.</summary>
    /// <param name="keys">The keys to delete.</param>
    /// <returns>The count of deleted entries.</returns>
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

    /// <summary>Asynchronously retrieves the value associated with <paramref name="key"/>.</summary>
    /// <param name="key">The entry key.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The stored value, or <see langword="default"/> if not found or expired.</returns>
    ValueTask<TValue?> GetAsync(TKey key, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return new ValueTask<TValue?>(Get(key));
    }

    /// <summary>Asynchronously sets <paramref name="value"/> under <paramref name="key"/> with an optional expiration <paramref name="ttl"/>.</summary>
    /// <param name="key">The entry key.</param>
    /// <param name="value">The value to store.</param>
    /// <param name="ttl">Optional time-to-live after which the entry expires.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    ValueTask SetAsync(TKey key, TValue value, TimeSpan? ttl = null, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Set(key, value, ttl);
        return default;
    }

    /// <summary>Asynchronously deletes the entry for <paramref name="key"/>.</summary>
    /// <param name="key">The entry key.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns><see langword="true"/> if the entry existed and was deleted; otherwise, <see langword="false"/>.</returns>
    ValueTask<bool> DeleteAsync(TKey key, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return new ValueTask<bool>(Delete(key));
    }

    /// <summary>Asynchronously checks whether <paramref name="key"/> exists in the store.</summary>
    /// <param name="key">The entry key.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns><see langword="true"/> if the entry exists and has not expired; otherwise, <see langword="false"/>.</returns>
    ValueTask<bool> ExistsAsync(TKey key, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return new ValueTask<bool>(Exists(key));
    }

    /// <summary>Asynchronously retrieves multiple entries by their keys.</summary>
    /// <param name="keys">The keys to look up.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A dictionary containing all found key-value pairs.</returns>
    ValueTask<Dictionary<TKey, TValue>> GetManyAsync(IEnumerable<TKey> keys, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return new ValueTask<Dictionary<TKey, TValue>>(GetMany(keys));
    }

    /// <summary>Asynchronously sets multiple key-value entries with an optional expiration <paramref name="ttl"/>.</summary>
    /// <param name="entries">The key-value pairs to store.</param>
    /// <param name="ttl">Optional time-to-live for all entries.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    ValueTask SetManyAsync(IEnumerable<KeyValuePair<TKey, TValue>> entries, TimeSpan? ttl = null, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        SetMany(entries, ttl);
        return default;
    }

    /// <summary>Asynchronously deletes multiple entries by their keys and returns the number of removed items.</summary>
    /// <param name="keys">The keys to delete.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The count of deleted entries.</returns>
    ValueTask<int> DeleteManyAsync(IEnumerable<TKey> keys, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return new ValueTask<int>(DeleteMany(keys));
    }
#endif
}