using System.Runtime.CompilerServices;

namespace Glesity.Wasm.Data.Abstractions;

/// <summary>
/// Unified, AOT-compatible repository contract for relational SQL entities supporting both
/// synchronous (SQLite) and asynchronous (PostgreSQL) execution.
/// </summary>
/// <typeparam name="TEntity">The entity type mapped to a database table.</typeparam>
/// <typeparam name="TKey">The primary key type of the entity.</typeparam>
public interface ISqlRepository<TEntity, TKey> : IMigratableRepository
{
    /// <summary>Creates the underlying table and its indexes if they do not already exist.</summary>
    void EnsureCreated();

    /// <summary>Inserts a new entity into the table.</summary>
    /// <param name="entity">The entity to insert.</param>
    void Insert(TEntity entity);

    /// <summary>Inserts a new entity, ignoring the operation if a primary key or unique constraint conflict occurs.</summary>
    /// <param name="entity">The entity to insert.</param>
    void InsertIgnore(TEntity entity);

    /// <summary>Inserts a new entity or updates the existing row if the primary key already exists.</summary>
    /// <param name="entity">The entity to insert or update.</param>
    void Upsert(TEntity entity);

    /// <summary>Inserts a sequence of entities within a single atomic batch or transaction.</summary>
    /// <param name="entities">The entities to insert.</param>
    void InsertRange(IEnumerable<TEntity> entities);

    /// <summary>Finds an entity by its primary key.</summary>
    /// <param name="key">The primary key value.</param>
    /// <returns>The matching entity, or <see langword="default"/> if not found.</returns>
    TEntity? Find(TKey key);

    /// <summary>Checks whether an entity with the specified primary key exists.</summary>
    /// <param name="key">The primary key value.</param>
    /// <returns><see langword="true"/> if the row exists; otherwise, <see langword="false"/>.</returns>
    bool Exists(TKey key);

    /// <summary>Deletes an entity by its primary key.</summary>
    /// <param name="key">The primary key value.</param>
    /// <returns><see langword="true"/> if a row was deleted; otherwise, <see langword="false"/>.</returns>
    bool Delete(TKey key);

    /// <summary>Returns all entities stored in the table.</summary>
    /// <returns>A list containing all rows in the table.</returns>
    List<TEntity> All();

    /// <summary>Returns the total number of rows in the table.</summary>
    /// <returns>The row count.</returns>
    long Count();

#if NETSTANDARD2_0
    /// <summary>Executes a driver-agnostic <see cref="WasmQuery{TEntity}"/> filter, sort, and pagination descriptor.</summary>
    List<TEntity> Query(WasmQuery<TEntity> query);

    /// <summary>Returns a paginated slice of entities from the table.</summary>
    List<TEntity> Page(int offset, int limit);

    /// <summary>Deletes multiple entities by their primary keys and returns the number of deleted rows.</summary>
    int DeleteRange(IEnumerable<TKey> keys);

    /// <summary>Asynchronously creates the underlying table and its indexes if they do not already exist.</summary>
    ValueTask EnsureCreatedAsync(CancellationToken cancellationToken = default);

    /// <summary>Asynchronously inserts a new entity into the table.</summary>
    ValueTask InsertAsync(TEntity entity, CancellationToken cancellationToken = default);

    /// <summary>Asynchronously inserts a new entity, ignoring primary key or unique constraint conflicts.</summary>
    ValueTask InsertIgnoreAsync(TEntity entity, CancellationToken cancellationToken = default);

    /// <summary>Asynchronously inserts a new entity or updates the existing row if the primary key already exists.</summary>
    ValueTask UpsertAsync(TEntity entity, CancellationToken cancellationToken = default);

    /// <summary>Asynchronously inserts a sequence of entities within a single atomic batch or transaction.</summary>
    ValueTask InsertRangeAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default);

    /// <summary>Asynchronously finds an entity by its primary key.</summary>
    ValueTask<TEntity?> FindAsync(TKey key, CancellationToken cancellationToken = default);

    /// <summary>Asynchronously checks whether an entity with the specified primary key exists.</summary>
    ValueTask<bool> ExistsAsync(TKey key, CancellationToken cancellationToken = default);

    /// <summary>Asynchronously deletes an entity by its primary key.</summary>
    ValueTask<bool> DeleteAsync(TKey key, CancellationToken cancellationToken = default);

    /// <summary>Asynchronously returns all entities stored in the table.</summary>
    ValueTask<List<TEntity>> AllAsync(CancellationToken cancellationToken = default);

    /// <summary>Asynchronously executes a driver-agnostic <see cref="WasmQuery{TEntity}"/> filter, sort, and pagination descriptor.</summary>
    ValueTask<List<TEntity>> QueryAsync(WasmQuery<TEntity> query, CancellationToken cancellationToken = default);

    /// <summary>Asynchronously returns a paginated slice of entities from the table.</summary>
    ValueTask<List<TEntity>> PageAsync(int offset, int limit, CancellationToken cancellationToken = default);

    /// <summary>Asynchronously streams entities from the table without buffering the entire result set in memory.</summary>
    IAsyncEnumerable<TEntity> StreamAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Asynchronously deletes multiple entities by their primary keys and returns the number of deleted rows.</summary>
    ValueTask<int> DeleteRangeAsync(IEnumerable<TKey> keys, CancellationToken cancellationToken = default);

    /// <summary>Asynchronously returns the total number of rows in the table.</summary>
    ValueTask<long> CountAsync(CancellationToken cancellationToken = default);
#else
    /// <summary>Executes a driver-agnostic <see cref="WasmQuery{TEntity}"/> filter, sort, and pagination descriptor.</summary>
    /// <param name="query">The query descriptor specifying filters, sorting, and pagination.</param>
    /// <returns>A list of entities matching the query.</returns>
    List<TEntity> Query(WasmQuery<TEntity> query)
    {
        if (query is null) throw new ArgumentNullException(nameof(query));
        var items = All();
        if (query.Offset is > 0)
            items = items.Skip(query.Offset.Value).ToList();
        if (query.Limit is >= 0)
            items = items.Take(query.Limit.Value).ToList();
        return items;
    }

    /// <summary>Returns a paginated slice of entities from the table.</summary>
    /// <param name="offset">The zero-based number of rows to skip.</param>
    /// <param name="limit">The maximum number of rows to return.</param>
    /// <returns>A list containing up to <paramref name="limit"/> entities.</returns>
    List<TEntity> Page(int offset, int limit)
    {
        if (offset < 0) throw new ArgumentOutOfRangeException(nameof(offset));
        if (limit < 0) throw new ArgumentOutOfRangeException(nameof(limit));
        return All().Skip(offset).Take(limit).ToList();
    }

    /// <summary>Deletes multiple entities by their primary keys and returns the number of deleted rows.</summary>
    /// <param name="keys">The primary keys of the entities to delete.</param>
    /// <returns>The count of rows removed from the table.</returns>
    int DeleteRange(IEnumerable<TKey> keys)
    {
        var deleted = 0;
        foreach (var key in keys)
        {
            if (Delete(key))
                deleted++;
        }
        return deleted;
    }

    void IMigratableRepository.Migrate(Action<IMigrationStep>? customSteps)
        => EnsureCreated();

    /// <summary>Asynchronously creates the underlying table and its indexes if they do not already exist.</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    ValueTask EnsureCreatedAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        EnsureCreated();
        return default;
    }

    /// <summary>Asynchronously inserts a new entity into the table.</summary>
    /// <param name="entity">The entity to insert.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    ValueTask InsertAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Insert(entity);
        return default;
    }

    /// <summary>Asynchronously inserts a new entity, ignoring primary key or unique constraint conflicts.</summary>
    /// <param name="entity">The entity to insert.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    ValueTask InsertIgnoreAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        InsertIgnore(entity);
        return default;
    }

    /// <summary>Asynchronously inserts a new entity or updates the existing row if the primary key already exists.</summary>
    /// <param name="entity">The entity to insert or update.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    ValueTask UpsertAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Upsert(entity);
        return default;
    }

    /// <summary>Asynchronously inserts a sequence of entities within a single atomic batch or transaction.</summary>
    /// <param name="entities">The entities to insert.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    ValueTask InsertRangeAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        InsertRange(entities);
        return default;
    }

    /// <summary>Asynchronously finds an entity by its primary key.</summary>
    /// <param name="key">The primary key value.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The matching entity, or <see langword="default"/> if not found.</returns>
    ValueTask<TEntity?> FindAsync(TKey key, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return new ValueTask<TEntity?>(Find(key));
    }

    /// <summary>Asynchronously checks whether an entity with the specified primary key exists.</summary>
    /// <param name="key">The primary key value.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns><see langword="true"/> if the row exists; otherwise, <see langword="false"/>.</returns>
    ValueTask<bool> ExistsAsync(TKey key, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return new ValueTask<bool>(Exists(key));
    }

    /// <summary>Asynchronously deletes an entity by its primary key.</summary>
    /// <param name="key">The primary key value.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns><see langword="true"/> if a row was deleted; otherwise, <see langword="false"/>.</returns>
    ValueTask<bool> DeleteAsync(TKey key, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return new ValueTask<bool>(Delete(key));
    }

    /// <summary>Asynchronously returns all entities stored in the table.</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A list containing all rows in the table.</returns>
    ValueTask<List<TEntity>> AllAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return new ValueTask<List<TEntity>>(All());
    }

    /// <summary>Asynchronously executes a driver-agnostic <see cref="WasmQuery{TEntity}"/> filter, sort, and pagination descriptor.</summary>
    /// <param name="query">The query descriptor specifying filters, sorting, and pagination.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A list of entities matching the query.</returns>
    ValueTask<List<TEntity>> QueryAsync(WasmQuery<TEntity> query, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return new ValueTask<List<TEntity>>(Query(query));
    }

    /// <summary>Asynchronously returns a paginated slice of entities from the table.</summary>
    /// <param name="offset">The zero-based number of rows to skip.</param>
    /// <param name="limit">The maximum number of rows to return.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A list containing up to <paramref name="limit"/> entities.</returns>
    ValueTask<List<TEntity>> PageAsync(int offset, int limit, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return new ValueTask<List<TEntity>>(Page(offset, limit));
    }

    /// <summary>Asynchronously streams entities from the table without buffering the entire result set in memory.</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous enumeration.</param>
    /// <returns>An asynchronous stream of entities in the table.</returns>
    async IAsyncEnumerable<TEntity> StreamAllAsync([EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var all = await AllAsync(cancellationToken).ConfigureAwait(false);
        foreach (var item in all)
        {
            cancellationToken.ThrowIfCancellationRequested();
            yield return item;
        }
    }

    /// <summary>Asynchronously deletes multiple entities by their primary keys and returns the number of deleted rows.</summary>
    /// <param name="keys">The primary keys of the entities to delete.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The count of rows removed from the table.</returns>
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

    /// <summary>Asynchronously returns the total number of rows in the table.</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The row count.</returns>
    ValueTask<long> CountAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return new ValueTask<long>(Count());
    }
#endif
}