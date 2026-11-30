namespace Glesity.Wasm.Data.Abstractions;

/// <summary>
/// Represents an atomic database transaction supporting both synchronous and asynchronous completion.
/// </summary>
public interface IDataTransaction : IDisposable, IAsyncDisposable
{
    /// <summary>Gets a value indicating whether the transaction has already been committed, rolled back, or disposed.</summary>
    bool IsCompleted { get; }

    /// <summary>Synchronously commits all operations performed within this transaction.</summary>
    void Commit();

    /// <summary>Synchronously rolls back all operations performed within this transaction.</summary>
    void Rollback();

    /// <summary>Asynchronously commits all operations performed within this transaction.</summary>
    ValueTask CommitAsync(CancellationToken cancellationToken = default)
#if NETSTANDARD2_0
        ;
#else
    {
        cancellationToken.ThrowIfCancellationRequested();
        Commit();
        return default;
    }
#endif

    /// <summary>Asynchronously rolls back all operations performed within this transaction.</summary>
    ValueTask RollbackAsync(CancellationToken cancellationToken = default)
#if NETSTANDARD2_0
        ;
#else
    {
        cancellationToken.ThrowIfCancellationRequested();
        Rollback();
        return default;
    }
#endif

#if !NETSTANDARD2_0
    ValueTask IAsyncDisposable.DisposeAsync()
    {
        Dispose();
        return default;
    }
#endif
}