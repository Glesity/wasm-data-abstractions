namespace Glesity.Wasm.Data.Abstractions;

public interface IAsyncDataTransaction : IAsyncDisposable
{
    ValueTask CommitAsync(CancellationToken cancellationToken = default);
    ValueTask RollbackAsync(CancellationToken cancellationToken = default);
}