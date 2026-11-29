namespace Glesity.Wasm.Data.Abstractions;

public interface ISqlRepository<TEntity, in TKey> : IKeyValueStore<TEntity, TKey>
{
    void EnsureCreated();
    void InsertIgnore(TEntity entity);
    long Count();
    List<TEntity> All();
}