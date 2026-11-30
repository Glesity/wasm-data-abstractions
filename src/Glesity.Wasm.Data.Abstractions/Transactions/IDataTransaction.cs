namespace Glesity.Wasm.Data.Abstractions;

/// <summary>
/// Represents a synchronous atomic database transaction.
/// </summary>
/// <remarks>
/// Implementations must automatically roll back uncommitted changes when <see cref="IDisposable.Dispose"/> is called.
/// Calling <see cref="Commit"/> or <see cref="Rollback"/> after <see cref="IsCompleted"/> is <see langword="true"/>
/// must throw <see cref="WasmDataTransactionException"/>.
/// </remarks>
public interface IDataTransaction : IDisposable
{
    /// <summary>
    /// Gets a value indicating whether the transaction has already been committed, rolled back, or disposed.
    /// </summary>
    bool IsCompleted { get; }

    /// <summary>
    /// Commits all operations performed within this transaction.
    /// </summary>
    /// <exception cref="WasmDataTransactionException">Thrown if the transaction has already completed.</exception>
    void Commit();

    /// <summary>
    /// Rolls back all operations performed within this transaction.
    /// </summary>
    /// <exception cref="WasmDataTransactionException">Thrown if the transaction has already completed.</exception>
    void Rollback();
}