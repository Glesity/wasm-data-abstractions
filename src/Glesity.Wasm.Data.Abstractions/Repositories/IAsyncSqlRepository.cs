using System.Runtime.CompilerServices;

namespace Glesity.Wasm.Data.Abstractions;

/// <summary>
/// Defines an asynchronous, AOT-compatible repository contract for relational SQL entities (e.g., PostgreSQL).
/// </summary>
/// <typeparam name="TEntity">The entity type mapped to a database table.</typeparam>
/// <typeparam name="TKey">The primary key type of the entity.</typeparam>
public interface IAsyncSqlRepository<TEntity, TKey>
{
    /// <summary>
    /// Asynchronously creates the underlying table and its indexes if they do not already exist.
    /// </summary>
    ValueTask EnsureCreatedAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Asynchronously inserts a new entity into the table.
    /// </summary>
    ValueTask InsertAsync(TEntity entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Asynchronously inserts a new entity, ignoring the operation if a primary key or unique constraint conflict occurs.
    /// </summary>
    ValueTask InsertIgnoreAsync(TEntity entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Asynchronously inserts a new entity or updates the existing row if the primary key already exists.
    /// </summary>
    ValueTask UpsertAsync(TEntity entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Asynchronously inserts a sequence of entities within a single atomic batch or transaction.
    /// </summary>
    ValueTask InsertRangeAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default);

    /// <summary>
    /// Asynchronously finds an entity by its primary key.
    /// </summary>
    ValueTask<TEntity?> FindAsync(TKey key, CancellationToken cancellationToken = default);

    /// <summary>
    /// Asynchronously checks whether an entity with the specified primary key exists.
    /// </summary>
    ValueTask<bool> ExistsAsync(TKey key, CancellationToken cancellationToken = default);

    /// <summary>
    /// Asynchronously deletes an entity by its primary key.
    /// </summary>
    ValueTask<bool> DeleteAsync(TKey key, CancellationToken cancellationToken = default);

    /// <summary>
    /// Asynchronously returns all entities stored in the table.
    /// </summary>
    /// <remarks>
    /// For large tables, prefer <see cref="PageAsync"/> or <see cref="StreamAllAsync"/> to avoid unbounded memory allocation.
    /// </remarks>
    ValueTask<List<TEntity>> AllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Asynchronously returns a paginated slice of entities from the table.
    /// </summary>
    /// <param name="offset">The zero-based number of rows to skip.</param>
    /// <param name="limit">The maximum number of rows to return.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
#if NETSTANDARD2_0
    ValueTask<List<TEntity>> PageAsync(int offset, int limit, CancellationToken cancellationToken = default);
#else
    async ValueTask<List<TEntity>> PageAsync(int offset, int limit, CancellationToken cancellationToken = default)
    {
        if (offset < 0) throw new ArgumentOutOfRangeException(nameof(offset));
        if (limit < 0) throw new ArgumentOutOfRangeException(nameof(limit));
        var all = await AllAsync(cancellationToken).ConfigureAwait(false);
        return all.Skip(offset).Take(limit).ToList();
    }
#endif

    /// <summary>
    /// Asynchronously streams entities from the table without buffering the entire result set in memory.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous enumeration.</param>
#if NETSTANDARD2_0
    IAsyncEnumerable<TEntity> StreamAllAsync(CancellationToken cancellationToken = default);
#else
    async IAsyncEnumerable<TEntity> StreamAllAsync([EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var all = await AllAsync(cancellationToken).ConfigureAwait(false);
        foreach (var item in all)
        {
            cancellationToken.ThrowIfCancellationRequested();
            yield return item;
        }
    }
#endif

    /// <summary>
    /// Asynchronously deletes multiple entities by their primary keys and returns the number of deleted rows.
    /// </summary>
#if NETSTANDARD2_0
    ValueTask<int> DeleteRangeAsync(IEnumerable<TKey> keys, CancellationToken cancellationToken = default);
#else
    async ValueTask<int> DeleteRangeAsync(IEnumerable<TKey> keys, CancellationToken cancellationToken = default)
    {
        var deleted = 0;
        foreach (var key in keys)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (await DeleteAsync(key, cancellationToken).ConfigureAwait(false))
                deleted++;
        }
        return deleted;
    }
#endif

    /// <summary>
    /// Asynchronously returns the total number of rows in the table.
    /// </summary>
    ValueTask<long> CountAsync(CancellationToken cancellationToken = default);
}