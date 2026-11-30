namespace Glesity.Wasm.Data.Abstractions;

/// <summary>
/// Unified, driver-agnostic SQL database connection supporting both synchronous (SQLite)
/// and asynchronous (PostgreSQL / WASI sockets) execution and transactions.
/// </summary>
public interface ISqlDatabase : IDisposable, IAsyncDisposable
{
    /// <summary>Synchronously executes one or more SQL statements that do not return rows.</summary>
    void Execute(string sql);

    /// <summary>Asynchronously executes one or more SQL statements that do not return rows.</summary>
    ValueTask ExecuteAsync(string sql, CancellationToken cancellationToken = default)
#if NETSTANDARD2_0
        ;
#else
    {
        cancellationToken.ThrowIfCancellationRequested();
        Execute(sql);
        return default;
    }
#endif

    /// <summary>Synchronously begins an explicit database transaction scope.</summary>
    IDataTransaction BeginTransaction();

    /// <summary>Asynchronously begins an explicit database transaction scope.</summary>
    ValueTask<IDataTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
#if NETSTANDARD2_0
        ;
#else
    {
        cancellationToken.ThrowIfCancellationRequested();
        return new ValueTask<IDataTransaction>(BeginTransaction());
    }
#endif

    /// <summary>Synchronously executes an action inside an atomic transaction.</summary>
    void InTransaction(Action action);

    /// <summary>Synchronously executes a function inside an atomic transaction.</summary>
    T InTransaction<T>(Func<T> func);

    /// <summary>Asynchronously executes an action inside an atomic transaction.</summary>
    ValueTask InTransactionAsync(Func<CancellationToken, ValueTask> action, CancellationToken cancellationToken = default)
#if NETSTANDARD2_0
        ;
#else
        => ExecuteInTransactionAsync(this, action, cancellationToken);
#endif

    /// <summary>Asynchronously executes a function inside an atomic transaction.</summary>
    ValueTask<T> InTransactionAsync<T>(Func<CancellationToken, ValueTask<T>> func, CancellationToken cancellationToken = default)
#if NETSTANDARD2_0
        ;
#else
        => ExecuteInTransactionAsync(this, func, cancellationToken);

    ValueTask IAsyncDisposable.DisposeAsync()
    {
        Dispose();
        return default;
    }

    private static async ValueTask ExecuteInTransactionAsync(
        ISqlDatabase db,
        Func<CancellationToken, ValueTask> action,
        CancellationToken cancellationToken)
    {
        await using var tx = await db.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        await action(cancellationToken).ConfigureAwait(false);
        await tx.CommitAsync(cancellationToken).ConfigureAwait(false);
    }

    private static async ValueTask<T> ExecuteInTransactionAsync<T>(
        ISqlDatabase db,
        Func<CancellationToken, ValueTask<T>> func,
        CancellationToken cancellationToken)
    {
        await using var tx = await db.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        var result = await func(cancellationToken).ConfigureAwait(false);
        await tx.CommitAsync(cancellationToken).ConfigureAwait(false);
        return result;
    }
#endif
}