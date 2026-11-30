namespace Glesity.Wasm.Data.Abstractions;

/// <summary>
/// Represents an asynchronous atomic database transaction.
/// </summary>
/// <remarks>
/// Implementations must automatically roll back uncommitted changes when <see cref="IAsyncDisposable.DisposeAsync"/> is called.
/// Calling <see cref="CommitAsync"/> or <see cref="RollbackAsync"/> after <see cref="IsCompleted"/> is <see langword="true"/>
/// must throw <see cref="WasmDataTransactionException"/>.
/// </remarks>
public interface IAsyncDataTransaction : IAsyncDisposable
{
    /// <summary>
    /// Gets a value indicating whether the transaction has already been committed, rolled back, or disposed.
    /// </summary>
    bool IsCompleted { get; }

    /// <summary>
    /// Asynchronously commits all operations performed within this transaction.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <exception cref="WasmDataTransactionException">Thrown if the transaction has already completed.</exception>
    ValueTask CommitAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Asynchronously rolls back all operations performed within this transaction.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <exception cref="WasmDataTransactionException">Thrown if the transaction has already completed.</exception>
    ValueTask RollbackAsync(CancellationToken cancellationToken = default);
}