using System.Threading.Tasks;

namespace Glesity.Wasm.Data.Abstractions;

public interface IAsyncKeyValueStore<TEntity, in TKey>
{
    ValueTask<TEntity?> FindAsync(TKey key, CancellationToken cancellationToken = default);
    ValueTask<bool> ExistsAsync(TKey key, CancellationToken cancellationToken = default);
    ValueTask UpsertAsync(TEntity entity, CancellationToken cancellationToken = default);
    ValueTask<bool> DeleteAsync(TKey key, CancellationToken cancellationToken = default);
}