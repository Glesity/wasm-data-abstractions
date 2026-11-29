namespace Glesity.Wasm.Data.Abstractions;

public interface IAsyncSqlRepository<TEntity, in TKey> : IAsyncKeyValueStore<TEntity, TKey>
{
    ValueTask EnsureCreatedAsync(CancellationToken cancellationToken = default);
    ValueTask InsertIgnoreAsync(TEntity entity, CancellationToken cancellationToken = default);
    ValueTask<long> CountAsync(CancellationToken cancellationToken = default);
    ValueTask<List<TEntity>> AllAsync(CancellationToken cancellationToken = default);
}