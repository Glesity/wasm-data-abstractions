using System.Threading.Tasks;

namespace Glesity.Wasm.Data.Abstractions;

/// <summary>
/// Defines an asynchronous key-value storage contract (e.g., for Redis or distributed WASI host stores).
/// </summary>
/// <typeparam name="TKey">The key type.</typeparam>
/// <typeparam name="TValue">The value type.</typeparam>
public interface IAsyncKeyValueStore<TKey, TValue> where TKey : notnull
{
    /// <summary>
    /// Asynchronously retrieves the value associated with the specified key.
    /// </summary>
    ValueTask<TValue?> GetAsync(TKey key, CancellationToken cancellationToken = default);

    /// <summary>
    /// Asynchronously stores or overwrites a value for the specified key.
    /// </summary>
    ValueTask SetAsync(TKey key, TValue value, CancellationToken cancellationToken = default);

    /// <summary>
    /// Asynchronously stores or overwrites a value for the specified key with an optional expiration duration.
    /// </summary>
#if NETSTANDARD2_0
    ValueTask SetAsync(TKey key, TValue value, TimeSpan? ttl, CancellationToken cancellationToken = default);
#else
    ValueTask SetAsync(TKey key, TValue value, TimeSpan? ttl, CancellationToken cancellationToken = default) =>
        SetAsync(key, value, cancellationToken);
#endif

    /// <summary>
    /// Asynchronously removes the entry associated with the specified key.
    /// </summary>
    ValueTask<bool> DeleteAsync(TKey key, CancellationToken cancellationToken = default);

    /// <summary>
    /// Asynchronously checks whether the specified key exists in the store.
    /// </summary>
    ValueTask<bool> ExistsAsync(TKey key, CancellationToken cancellationToken = default);

    /// <summary>
    /// Asynchronously retrieves values for multiple keys in a single batch operation.
    /// </summary>
#if NETSTANDARD2_0
    ValueTask<Dictionary<TKey, TValue>> GetManyAsync(IEnumerable<TKey> keys, CancellationToken cancellationToken = default);
#else
    async ValueTask<Dictionary<TKey, TValue>> GetManyAsync(IEnumerable<TKey> keys, CancellationToken cancellationToken = default)
    {
        var result = new Dictionary<TKey, TValue>();
        foreach (var key in keys)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (await ExistsAsync(key, cancellationToken).ConfigureAwait(false) &&
                await GetAsync(key, cancellationToken).ConfigureAwait(false) is { } val)
            {
                result[key] = val;
            }
        }
        return result;
    }
#endif

    /// <summary>
    /// Asynchronously stores or overwrites multiple key-value pairs in a single batch operation.
    /// </summary>
#if NETSTANDARD2_0
    ValueTask SetManyAsync(IEnumerable<KeyValuePair<TKey, TValue>> entries, TimeSpan? ttl = null, CancellationToken cancellationToken = default);
#else
    async ValueTask SetManyAsync(IEnumerable<KeyValuePair<TKey, TValue>> entries, TimeSpan? ttl = null, CancellationToken cancellationToken = default)
    {
        foreach (var entry in entries)
        {
            cancellationToken.ThrowIfCancellationRequested();
            await SetAsync(entry.Key, entry.Value, ttl, cancellationToken).ConfigureAwait(false);
        }
    }
#endif

    /// <summary>
    /// Asynchronously deletes multiple keys in a single batch operation and returns the number of removed entries.
    /// </summary>
#if NETSTANDARD2_0
    ValueTask<int> DeleteManyAsync(IEnumerable<TKey> keys, CancellationToken cancellationToken = default);
#else
    async ValueTask<int> DeleteManyAsync(IEnumerable<TKey> keys, CancellationToken cancellationToken = default)
    {
        var count = 0;
        foreach (var key in keys)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (await DeleteAsync(key, cancellationToken).ConfigureAwait(false))
                count++;
        }
        return count;
    }
#endif
}