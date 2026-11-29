namespace Glesity.Wasm.Data.Abstractions;

public interface IKeyValueStore<TEntity, in TKey>
{
    TEntity? Find(TKey key);
    bool Exists(TKey key);
    void Upsert(TEntity entity);
    bool Delete(TKey key);
}