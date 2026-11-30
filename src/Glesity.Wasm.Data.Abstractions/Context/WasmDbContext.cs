namespace Glesity.Wasm.Data.Abstractions;

/// <summary>
/// Unified, driver-agnostic, zero-reflection database context supporting <see cref="WasmDbSet{TEntity, TKey}"/>
/// change batching, atomic <see cref="SaveChanges"/> / <see cref="SaveChangesAsync"/>, and declarative schema migrations.
/// </summary>
/// <param name="database">The underlying driver-agnostic database connection.</param>
public abstract class WasmDbContext(ISqlDatabase database) : IDisposable, IAsyncDisposable
{
    private readonly Dictionary<Type, IWasmDbSet> _sets = [];
    private readonly List<IWasmDbSet> _orderedSets = [];
    private bool _disposed;

    /// <summary>Gets the underlying driver-agnostic <see cref="ISqlDatabase"/> instance.</summary>
    public ISqlDatabase Database { get; } = database ?? throw new ArgumentNullException(nameof(database));

    /// <summary>Gets a value indicating whether any registered <see cref="WasmDbSet{TEntity, TKey}"/> has staged changes.</summary>
    public bool HasChanges
    {
        get
        {
            for (var i = 0; i < _orderedSets.Count; i++)
            {
                if (_orderedSets[i].HasChanges)
                    return true;
            }
            return false;
        }
    }

    /// <summary>Registers a <see cref="WasmDbSet{TEntity, TKey}"/> for <typeparamref name="TEntity"/>.</summary>
    /// <typeparam name="TEntity">The entity type.</typeparam>
    /// <typeparam name="TKey">The primary key type.</typeparam>
    /// <param name="repository">The underlying entity repository.</param>
    /// <param name="keySelector">Optional primary key selector required when calling <see cref="WasmDbSet{TEntity, TKey}.Remove"/>.</param>
    /// <returns>The registered <see cref="WasmDbSet{TEntity, TKey}"/>.</returns>
    protected WasmDbSet<TEntity, TKey> RegisterSet<TEntity, TKey>(
        ISqlRepository<TEntity, TKey> repository,
        Func<TEntity, TKey>? keySelector = null)
    {
        var set = new WasmDbSet<TEntity, TKey>(repository, keySelector);
        _sets[typeof(TEntity)] = set;
        _orderedSets.Add(set);
        return set;
    }

    /// <summary>Returns the registered <see cref="WasmDbSet{TEntity, TKey}"/> for <typeparamref name="TEntity"/>.</summary>
    /// <typeparam name="TEntity">The entity type.</typeparam>
    /// <typeparam name="TKey">The primary key type.</typeparam>
    /// <returns>The registered <see cref="WasmDbSet{TEntity, TKey}"/>.</returns>
    /// <exception cref="InvalidOperationException">Thrown if <typeparamref name="TEntity"/> is not registered in this context.</exception>
    public WasmDbSet<TEntity, TKey> Set<TEntity, TKey>()
    {
        if (_sets.TryGetValue(typeof(TEntity), out var set))
            return (WasmDbSet<TEntity, TKey>)set;

        throw new InvalidOperationException(
            $"Entity type '{typeof(TEntity).FullName}' is not registered in '{GetType().FullName}'. " +
            $"Ensure the entity is declared on the context or registered via RegisterSet.");
    }

    /// <summary>Synchronously creates and synchronizes all registered tables and indexes with their entity models.</summary>
    public virtual void MigrateAll()
    {
        for (var i = 0; i < _orderedSets.Count; i++)
            _orderedSets[i].Migrate(OnMigrating);
    }

    /// <summary>Asynchronously creates and synchronizes all registered tables and indexes with their entity models.</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    public virtual async ValueTask MigrateAllAsync(CancellationToken cancellationToken = default)
    {
        for (var i = 0; i < _orderedSets.Count; i++)
            await _orderedSets[i].MigrateAsync(OnMigrating, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Invoked during <see cref="MigrateAll"/> or <see cref="MigrateAllAsync"/> after automatic schema synchronization
    /// to execute optional one-time data migrations via <see cref="IMigrationStep.RunOnce"/>.
    /// </summary>
    /// <param name="step">The migration step helper.</param>
    protected virtual void OnMigrating(IMigrationStep step)
    {
    }

    /// <summary>Synchronously and atomically persists all staged changes across all sets within a single transaction.</summary>
    /// <returns>The total number of rows affected.</returns>
    public int SaveChanges()
    {
        if (!HasChanges)
            return 0;

        return Database.InTransaction(() =>
        {
            var total = 0;
            for (var i = 0; i < _orderedSets.Count; i++)
                total += _orderedSets[i].FlushChanges();
            return total;
        });
    }

    /// <summary>Asynchronously and atomically persists all staged changes across all sets within a single transaction.</summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The total number of rows affected.</returns>
    public async ValueTask<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        if (!HasChanges)
            return 0;

        return await Database.InTransactionAsync(async ct =>
        {
            var total = 0;
            for (var i = 0; i < _orderedSets.Count; i++)
                total += await _orderedSets[i].FlushChangesAsync(ct).ConfigureAwait(false);
            return total;
        }, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Discards all staged changes across all registered sets.</summary>
    public void DiscardChanges()
    {
        for (var i = 0; i < _orderedSets.Count; i++)
            _orderedSets[i].ClearChanges();
    }

    /// <summary>Executes an action inside a synchronous atomic database transaction.</summary>
    /// <param name="action">The transactional work to perform.</param>
    public void InTransaction(Action action) => Database.InTransaction(action);

    /// <summary>Executes a function inside a synchronous atomic database transaction.</summary>
    /// <typeparam name="T">The return type of the transactional function.</typeparam>
    /// <param name="func">The transactional work to perform.</param>
    /// <returns>The value returned by <paramref name="func"/>.</returns>
    public T InTransaction<T>(Func<T> func) => Database.InTransaction(func);

    /// <summary>Executes an asynchronous action inside an atomic database transaction.</summary>
    /// <param name="action">The asynchronous transactional work to perform.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    public ValueTask InTransactionAsync(Func<CancellationToken, ValueTask> action, CancellationToken cancellationToken = default)
        => Database.InTransactionAsync(action, cancellationToken);

    /// <summary>Executes an asynchronous function inside an atomic database transaction.</summary>
    /// <typeparam name="T">The return type of the transactional function.</typeparam>
    /// <param name="func">The asynchronous transactional work to perform.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>The value returned by <paramref name="func"/>.</returns>
    public ValueTask<T> InTransactionAsync<T>(Func<CancellationToken, ValueTask<T>> func, CancellationToken cancellationToken = default)
        => Database.InTransactionAsync(func, cancellationToken);

    /// <inheritdoc />
    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;
        Dispose(disposing: true);
        Database.Dispose();
        GC.SuppressFinalize(this);
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        if (_disposed)
            return;

        _disposed = true;
        await DisposeAsyncCore().ConfigureAwait(false);
        await Database.DisposeAsync().ConfigureAwait(false);
        GC.SuppressFinalize(this);
    }

    /// <summary>Releases additional synchronous managed resources owned by derived contexts.</summary>
    /// <param name="disposing"><see langword="true"/> when called from <see cref="Dispose()"/>.</param>
    protected virtual void Dispose(bool disposing)
    {
    }

    /// <summary>Releases additional asynchronous managed resources owned by derived contexts.</summary>
    protected virtual ValueTask DisposeAsyncCore() => default;
}