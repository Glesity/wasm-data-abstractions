namespace Glesity.Wasm.Data.Abstractions;

/// <summary>
/// Defines a synchronous, AOT-compatible repository contract for relational SQL entities.
/// </summary>
/// <typeparam name="TEntity">The entity type mapped to a database table.</typeparam>
/// <typeparam name="TKey">The primary key type of the entity.</typeparam>
public interface ISqlRepository<TEntity, TKey>
{
    /// <summary>
    /// Creates the underlying table and its indexes if they do not already exist.
    /// </summary>
    void EnsureCreated();

    /// <summary>
    /// Inserts a new entity into the table.
    /// </summary>
    /// <param name="entity">The entity to insert.</param>
    void Insert(TEntity entity);

    /// <summary>
    /// Inserts a new entity, ignoring the operation if a primary key or unique constraint conflict occurs.
    /// </summary>
    /// <param name="entity">The entity to insert.</param>
    void InsertIgnore(TEntity entity);

    /// <summary>
    /// Inserts a new entity or updates the existing row if the primary key already exists.
    /// </summary>
    /// <param name="entity">The entity to insert or update.</param>
    void Upsert(TEntity entity);

    /// <summary>
    /// Inserts a sequence of entities within a single atomic batch or transaction.
    /// </summary>
    /// <param name="entities">The entities to insert.</param>
    void InsertRange(IEnumerable<TEntity> entities);

    /// <summary>
    /// Finds an entity by its primary key.
    /// </summary>
    /// <param name="key">The primary key value.</param>
    /// <returns>The matching entity, or <see langword="default"/> if not found.</returns>
    TEntity? Find(TKey key);

    /// <summary>
    /// Checks whether an entity with the specified primary key exists.
    /// </summary>
    /// <param name="key">The primary key value.</param>
    /// <returns><see langword="true"/> if the row exists; otherwise, <see langword="false"/>.</returns>
    bool Exists(TKey key);

    /// <summary>
    /// Deletes an entity by its primary key.
    /// </summary>
    /// <param name="key">The primary key value.</param>
    /// <returns><see langword="true"/> if a row was deleted; otherwise, <see langword="false"/>.</returns>
    bool Delete(TKey key);

    /// <summary>
    /// Returns all entities stored in the table.
    /// </summary>
    /// <returns>A list containing all rows in the table.</returns>
    List<TEntity> All();

    /// <summary>
    /// Returns a paginated slice of entities from the table.
    /// </summary>
    /// <param name="offset">The zero-based number of rows to skip.</param>
    /// <param name="limit">The maximum number of rows to return.</param>
    /// <returns>A list containing up to <paramref name="limit"/> entities.</returns>
#if NETSTANDARD2_0
    List<TEntity> Page(int offset, int limit);
#else
    List<TEntity> Page(int offset, int limit)
    {
        if (offset < 0) throw new ArgumentOutOfRangeException(nameof(offset));
        if (limit < 0) throw new ArgumentOutOfRangeException(nameof(limit));
        return All().Skip(offset).Take(limit).ToList();
    }
#endif

    /// <summary>
    /// Deletes multiple entities by their primary keys and returns the number of deleted rows.
    /// </summary>
    /// <param name="keys">The primary keys of the entities to delete.</param>
    /// <returns>The count of rows removed from the table.</returns>
#if NETSTANDARD2_0
    int DeleteRange(IEnumerable<TKey> keys);
#else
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
#endif

    /// <summary>
    /// Returns the total number of rows in the table.
    /// </summary>
    /// <returns>The row count.</returns>
    long Count();
}