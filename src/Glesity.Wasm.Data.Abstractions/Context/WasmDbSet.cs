namespace Glesity.Wasm.Data.Abstractions;

/// <summary>
/// Non-generic contract used by <see cref="WasmDbContext"/> to flush pending changes
/// and execute schema migrations without runtime reflection.
/// </summary>
public interface IWasmDbSet : IMigratableRepository
{
    /// <summary>Gets a value indicating whether there are staged <c>Add</c>, <c>Update</c>, or <c>Remove</c> operations.</summary>
    bool HasChanges { get; }

    /// <summary>Synchronously applies all staged operations to the underlying repository.</summary>
    /// <returns>The number of state changes written to the database.</returns>
    int FlushChanges();

    /// <summary>Asynchronously applies all staged operations to the underlying repository.</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The number of state changes written to the database.</returns>
    ValueTask<int> FlushChangesAsync(CancellationToken cancellationToken = default);

    /// <summary>Clears all staged operations without writing them to the database.</summary>
    void ClearChanges();
}

/// <summary>
/// Provides an EF Core-style, AOT-safe set for querying and staging changes to <typeparamref name="TEntity"/>
/// over any <see cref="ISqlRepository{TEntity, TKey}"/>.
/// </summary>
/// <typeparam name="TEntity">The entity type (class, record, or struct) mapped to a database table.</typeparam>
/// <typeparam name="TKey">The primary key type of the entity.</typeparam>
/// <param name="repository">The underlying driver-agnostic entity repository.</param>
/// <param name="keySelector">Optional primary key selector required when calling <see cref="Remove"/> or <see cref="RemoveRange"/>.</param>
public sealed class WasmDbSet<TEntity, TKey>(
    ISqlRepository<TEntity, TKey> repository,
    Func<TEntity, TKey>? keySelector = null) : IWasmDbSet
{
    private readonly ISqlRepository<TEntity, TKey> _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    private readonly List<PendingChange> _pending = [];

    /// <summary>Gets the underlying driver-agnostic repository.</summary>
    public ISqlRepository<TEntity, TKey> Repository => _repository;

    /// <inheritdoc />
    public bool HasChanges => _pending.Count > 0;

    /// <summary>Starts a driver-agnostic fluent <see cref="WasmQuery{TEntity}"/> over this set.</summary>
    /// <returns>A new <see cref="WasmQuery{TEntity}"/> bound to this repository.</returns>
    public WasmQuery<TEntity> Query() => new(_repository.Query, _repository.QueryAsync);

    /// <summary>
    /// Filters entities using a C# lambda predicate.
    /// Translated into parameterized SQL by source-generated C# Interceptors when possible,
    /// falling back to in-memory filtering for arbitrary delegates.
    /// </summary>
    /// <param name="predicate">The filter predicate.</param>
    /// <returns>A new <see cref="WasmQuery{TEntity}"/> with <paramref name="predicate"/> applied.</returns>
    public WasmQuery<TEntity> Where(Func<TEntity, bool> predicate) => Query().Where(predicate);

    /// <summary>Starts a filtered <see cref="WasmQuery{TEntity}"/> with a pre-translated <see cref="SqlCondition"/>.</summary>
    /// <param name="condition">The SQL condition to apply.</param>
    /// <returns>A new <see cref="WasmQuery{TEntity}"/> with <paramref name="condition"/> applied.</returns>
    public WasmQuery<TEntity> WhereSql(SqlCondition condition) => Query().WhereSql(condition);

    /// <summary>
    /// Sorts entities in ascending order by the selected property.
    /// Translated into SQL <c>ORDER BY</c> by source-generated C# Interceptors when possible.
    /// </summary>
    /// <typeparam name="TSortKey">The sort key type.</typeparam>
    /// <param name="keySelector">The property selector expression.</param>
    /// <returns>A new ordered <see cref="WasmQuery{TEntity}"/>.</returns>
    public WasmQuery<TEntity> OrderBy<TSortKey>(Func<TEntity, TSortKey> keySelector) => Query().OrderBy(keySelector);

    /// <summary>
    /// Sorts entities in descending order by the selected property.
    /// Translated into SQL <c>ORDER BY ... DESC</c> by source-generated C# Interceptors when possible.
    /// </summary>
    /// <typeparam name="TSortKey">The sort key type.</typeparam>
    /// <param name="keySelector">The property selector expression.</param>
    /// <returns>A new ordered <see cref="WasmQuery{TEntity}"/>.</returns>
    public WasmQuery<TEntity> OrderByDescending<TSortKey>(Func<TEntity, TSortKey> keySelector)
        => Query().OrderByDescending(keySelector);

    /// <summary>Starts an ordered <see cref="WasmQuery{TEntity}"/> with a pre-translated <see cref="SqlSort"/>.</summary>
    /// <param name="sort">The SQL sort descriptor to apply.</param>
    /// <returns>A new ordered <see cref="WasmQuery{TEntity}"/>.</returns>
    public WasmQuery<TEntity> OrderBySql(SqlSort sort) => Query().OrderBySql(sort);

    /// <summary>Stages a new entity to be inserted on <see cref="WasmDbContext.SaveChanges"/> or <see cref="WasmDbContext.SaveChangesAsync"/>.</summary>
    /// <param name="entity">The entity to insert.</param>
    public void Add(TEntity entity)
    {
        if (entity is null) throw new ArgumentNullException(nameof(entity));
        _pending.Add(new PendingChange(ChangeKind.Add, entity, default));
    }

    /// <summary>Stages a sequence of new entities to be inserted.</summary>
    /// <param name="entities">The entities to insert.</param>
    public void AddRange(IEnumerable<TEntity> entities)
    {
        if (entities is null) throw new ArgumentNullException(nameof(entities));
        foreach (var entity in entities)
            Add(entity);
    }

    /// <summary>Stages an entity to be inserted or updated (upserted).</summary>
    /// <param name="entity">The entity to insert or update.</param>
    public void Update(TEntity entity)
    {
        if (entity is null) throw new ArgumentNullException(nameof(entity));
        _pending.Add(new PendingChange(ChangeKind.Update, entity, default));
    }

    /// <summary>Stages a sequence of entities to be inserted or updated.</summary>
    /// <param name="entities">The entities to insert or update.</param>
    public void UpdateRange(IEnumerable<TEntity> entities)
    {
        if (entities is null) throw new ArgumentNullException(nameof(entities));
        foreach (var entity in entities)
            Update(entity);
    }

    /// <summary>Stages an entity to be deleted by its primary key.</summary>
    /// <param name="entity">The entity to delete.</param>
    public void Remove(TEntity entity)
    {
        if (entity is null) throw new ArgumentNullException(nameof(entity));
        if (keySelector is null)
            throw new InvalidOperationException(
                $"Cannot call Remove({typeof(TEntity).Name}) without a configured key selector. Use RemoveByKey(key) instead.");

        _pending.Add(new PendingChange(ChangeKind.Remove, default, keySelector(entity)));
    }

    /// <summary>Stages a sequence of entities to be deleted by their primary keys.</summary>
    /// <param name="entities">The entities to delete.</param>
    public void RemoveRange(IEnumerable<TEntity> entities)
    {
        if (entities is null) throw new ArgumentNullException(nameof(entities));
        foreach (var entity in entities)
            Remove(entity);
    }

    /// <summary>Stages an entity to be deleted by its primary key.</summary>
    /// <param name="key">The primary key of the entity to delete.</param>
    public void RemoveByKey(TKey key)
        => _pending.Add(new PendingChange(ChangeKind.Remove, default, key));

    /// <summary>Synchronously finds an entity by its primary key.</summary>
    /// <param name="key">The primary key value.</param>
    /// <returns>The matching entity, or <see langword="default"/> if not found.</returns>
    public TEntity? Find(TKey key) => _repository.Find(key);

    /// <summary>Asynchronously finds an entity by its primary key.</summary>
    /// <param name="key">The primary key value.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The matching entity, or <see langword="default"/> if not found.</returns>
    public ValueTask<TEntity?> FindAsync(TKey key, CancellationToken cancellationToken = default)
        => _repository.FindAsync(key, cancellationToken);

    /// <summary>Synchronously checks whether an entity with the specified primary key exists.</summary>
    /// <param name="key">The primary key value.</param>
    /// <returns><see langword="true"/> if the row exists; otherwise, <see langword="false"/>.</returns>
    public bool Exists(TKey key) => _repository.Exists(key);

    /// <summary>Asynchronously checks whether an entity with the specified primary key exists.</summary>
    /// <param name="key">The primary key value.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns><see langword="true"/> if the row exists; otherwise, <see langword="false"/>.</returns>
    public ValueTask<bool> ExistsAsync(TKey key, CancellationToken cancellationToken = default)
        => _repository.ExistsAsync(key, cancellationToken);

    /// <summary>Synchronously returns all entities stored in the table.</summary>
    /// <returns>A list containing all rows in the table.</returns>
    public List<TEntity> ToList() => _repository.All();

    /// <summary>Asynchronously returns all entities stored in the table.</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A list containing all rows in the table.</returns>
    public ValueTask<List<TEntity>> ToListAsync(CancellationToken cancellationToken = default)
        => _repository.AllAsync(cancellationToken);

    /// <summary>Asynchronously streams entities from the table without buffering the entire result set in memory.</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous enumeration.</param>
    /// <returns>An asynchronous stream of entities in the table.</returns>
    public IAsyncEnumerable<TEntity> StreamAllAsync(CancellationToken cancellationToken = default)
        => _repository.StreamAllAsync(cancellationToken);

    /// <summary>Synchronously returns a paginated slice of entities from the table.</summary>
    /// <param name="offset">The zero-based number of rows to skip.</param>
    /// <param name="limit">The maximum number of rows to return.</param>
    /// <returns>A list containing up to <paramref name="limit"/> entities.</returns>
    public List<TEntity> Page(int offset, int limit) => _repository.Page(offset, limit);

    /// <summary>Asynchronously returns a paginated slice of entities from the table.</summary>
    /// <param name="offset">The zero-based number of rows to skip.</param>
    /// <param name="limit">The maximum number of rows to return.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A list containing up to <paramref name="limit"/> entities.</returns>
    public ValueTask<List<TEntity>> PageAsync(int offset, int limit, CancellationToken cancellationToken = default)
        => _repository.PageAsync(offset, limit, cancellationToken);

    /// <summary>Synchronously returns the total number of rows in the table.</summary>
    /// <returns>The row count.</returns>
    public long Count() => _repository.Count();

    /// <summary>Asynchronously returns the total number of rows in the table.</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The row count.</returns>
    public ValueTask<long> CountAsync(CancellationToken cancellationToken = default)
        => _repository.CountAsync(cancellationToken);

    /// <inheritdoc />
    public void Migrate(Action<IMigrationStep>? customSteps = null) => _repository.Migrate(customSteps);

    /// <inheritdoc />
    public ValueTask MigrateAsync(Action<IMigrationStep>? customSteps = null, CancellationToken cancellationToken = default)
        => _repository.MigrateAsync(customSteps, cancellationToken);

    /// <inheritdoc />
    public int FlushChanges()
    {
        if (_pending.Count == 0)
            return 0;

        var affected = 0;
        for (var i = 0; i < _pending.Count; i++)
        {
            var change = _pending[i];
            switch (change.Kind)
            {
                case ChangeKind.Add:
                    _repository.Insert(change.Entity!);
                    affected++;
                    break;
                case ChangeKind.Update:
                    _repository.Upsert(change.Entity!);
                    affected++;
                    break;
                case ChangeKind.Remove:
                    if (_repository.Delete(change.Key!))
                        affected++;
                    break;
            }
        }

        _pending.Clear();
        return affected;
    }

    /// <inheritdoc />
    public async ValueTask<int> FlushChangesAsync(CancellationToken cancellationToken = default)
    {
        if (_pending.Count == 0)
            return 0;

        var affected = 0;
        for (var i = 0; i < _pending.Count; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var change = _pending[i];
            switch (change.Kind)
            {
                case ChangeKind.Add:
                    await _repository.InsertAsync(change.Entity!, cancellationToken).ConfigureAwait(false);
                    affected++;
                    break;
                case ChangeKind.Update:
                    await _repository.UpsertAsync(change.Entity!, cancellationToken).ConfigureAwait(false);
                    affected++;
                    break;
                case ChangeKind.Remove:
                    if (await _repository.DeleteAsync(change.Key!, cancellationToken).ConfigureAwait(false))
                        affected++;
                    break;
            }
        }

        _pending.Clear();
        return affected;
    }

    /// <inheritdoc />
    public void ClearChanges() => _pending.Clear();

    private enum ChangeKind : byte { Add, Update, Remove }

    private readonly struct PendingChange(ChangeKind kind, TEntity? entity, TKey? key)
    {
        public ChangeKind Kind { get; } = kind;
        public TEntity? Entity { get; } = entity;
        public TKey? Key { get; } = key;
    }
}