namespace Glesity.Wasm.Data.Abstractions.Tests;

public sealed class RepositoryContractTests
{
    [Fact]
    public void SqlRepository_Default_Page_And_DeleteRange_Work_On_Empty_And_Populated_Stores()
    {
        ISqlRepository<TestItem, int> repo = new InMemorySqlRepo();

        Assert.Empty(repo.All());
        Assert.Empty(repo.Page(0, 10));
        Assert.Equal(0, repo.DeleteRange([1, 2]));

        repo.InsertRange([
            new TestItem(1, "A"),
            new TestItem(2, "B"),
            new TestItem(3, "C"),
            new TestItem(4, "D")
        ]);

        var page = repo.Page(offset: 1, limit: 2);
        Assert.Equal(["B", "C"], page.Select(x => x.Name));

        Assert.Throws<ArgumentOutOfRangeException>(() => repo.Page(-1, 5));
        Assert.Throws<ArgumentOutOfRangeException>(() => repo.Page(0, -1));

        var deleted = repo.DeleteRange([2, 4, 99]);
        Assert.Equal(2, deleted);
        Assert.Equal(2L, repo.Count());
    }

    [Fact]
    public async Task AsyncSqlRepository_Supports_PageAsync_StreamAllAsync_And_Cancellation()
    {
        IAsyncSqlRepository<TestItem, int> repo = new InMemorySqlRepo();
        await repo.InsertRangeAsync([
            new TestItem(1, "One"),
            new TestItem(2, "Two"),
            new TestItem(3, "Three")
        ]);

        var page = await repo.PageAsync(1, 2);
        Assert.Equal(["Two", "Three"], page.Select(x => x.Name));

        var streamed = new List<string>();
        await foreach (var item in repo.StreamAllAsync())
            streamed.Add(item.Name);
        Assert.Equal(["One", "Two", "Three"], streamed);

        using var cts = new CancellationTokenSource();
        cts.Cancel();

        await Assert.ThrowsAsync<OperationCanceledException>(async () =>
        {
            await foreach (var _ in repo.StreamAllAsync(cts.Token))
            {
            }
        });
    }

    [Fact]
    public async Task KeyValueStore_Supports_Batch_Operations_And_Cancellation()
    {
        IKeyValueStore<string, int> syncKv = new InMemoryKvStore();
        syncKv.SetMany([
            new KeyValuePair<string, int>("k1", 10),
            new KeyValuePair<string, int>("k2", 20),
            new KeyValuePair<string, int>("k3", 30)
        ], TimeSpan.FromMinutes(5));

        var batch = syncKv.GetMany(["k1", "k3", "missing"]);
        Assert.Equal(2, batch.Count);
        Assert.Equal(10, batch["k1"]);
        Assert.Equal(30, batch["k3"]);

        Assert.Equal(2, syncKv.DeleteMany(["k1", "k2", "missing"]));
        Assert.False(syncKv.Exists("k1"));
        Assert.True(syncKv.Exists("k3"));

        IAsyncKeyValueStore<string, int> asyncKv = new InMemoryKvStore();
        await asyncKv.SetManyAsync([
            new KeyValuePair<string, int>("a", 1),
            new KeyValuePair<string, int>("b", 2)
        ]);

        var asyncBatch = await asyncKv.GetManyAsync(["a", "b"]);
        Assert.Equal(2, asyncBatch.Count);

        using var cts = new CancellationTokenSource();
        cts.Cancel();
        await Assert.ThrowsAsync<OperationCanceledException>(() =>
            asyncKv.DeleteManyAsync(["a"], cts.Token).AsTask());
    }

    private sealed record TestItem(int Id, string Name);

    private sealed class InMemorySqlRepo : ISqlRepository<TestItem, int>, IAsyncSqlRepository<TestItem, int>
    {
        private readonly Dictionary<int, TestItem> _items = [];

        public void EnsureCreated() { }
        public void Insert(TestItem entity) => _items.Add(entity.Id, entity);
        public void InsertIgnore(TestItem entity) => _items.TryAdd(entity.Id, entity);
        public void Upsert(TestItem entity) => _items[entity.Id] = entity;
        public void InsertRange(IEnumerable<TestItem> entities) { foreach (var e in entities) Insert(e); }
        public TestItem? Find(int key) => _items.GetValueOrDefault(key);
        public bool Exists(int key) => _items.ContainsKey(key);
        public bool Delete(int key) => _items.Remove(key);
        public List<TestItem> All() => [.. _items.Values];
        public long Count() => _items.Count;

        public ValueTask EnsureCreatedAsync(CancellationToken ct = default) { ct.ThrowIfCancellationRequested(); return default; }
        public ValueTask InsertAsync(TestItem entity, CancellationToken ct = default) { ct.ThrowIfCancellationRequested(); Insert(entity); return default; }
        public ValueTask InsertIgnoreAsync(TestItem entity, CancellationToken ct = default) { ct.ThrowIfCancellationRequested(); InsertIgnore(entity); return default; }
        public ValueTask UpsertAsync(TestItem entity, CancellationToken ct = default) { ct.ThrowIfCancellationRequested(); Upsert(entity); return default; }
        public ValueTask InsertRangeAsync(IEnumerable<TestItem> entities, CancellationToken ct = default) { ct.ThrowIfCancellationRequested(); InsertRange(entities); return default; }
        public ValueTask<TestItem?> FindAsync(int key, CancellationToken ct = default) { ct.ThrowIfCancellationRequested(); return ValueTask.FromResult(Find(key)); }
        public ValueTask<bool> ExistsAsync(int key, CancellationToken ct = default) { ct.ThrowIfCancellationRequested(); return ValueTask.FromResult(Exists(key)); }
        public ValueTask<bool> DeleteAsync(int key, CancellationToken ct = default) { ct.ThrowIfCancellationRequested(); return ValueTask.FromResult(Delete(key)); }
        public ValueTask<List<TestItem>> AllAsync(CancellationToken ct = default) { ct.ThrowIfCancellationRequested(); return ValueTask.FromResult(All()); }
        public ValueTask<long> CountAsync(CancellationToken ct = default) { ct.ThrowIfCancellationRequested(); return ValueTask.FromResult(Count()); }
    }

    private sealed class InMemoryKvStore : IKeyValueStore<string, int>, IAsyncKeyValueStore<string, int>
    {
        private readonly Dictionary<string, int> _data = [];

        public int Get(string key) => _data.GetValueOrDefault(key);
        public void Set(string key, int value) => _data[key] = value;
        public bool Delete(string key) => _data.Remove(key);
        public bool Exists(string key) => _data.ContainsKey(key);

        public ValueTask<int> GetAsync(string key, CancellationToken ct = default) { ct.ThrowIfCancellationRequested(); return ValueTask.FromResult(Get(key)); }
        public ValueTask SetAsync(string key, int value, CancellationToken ct = default) { ct.ThrowIfCancellationRequested(); Set(key, value); return default; }
        public ValueTask<bool> DeleteAsync(string key, CancellationToken ct = default) { ct.ThrowIfCancellationRequested(); return ValueTask.FromResult(Delete(key)); }
        public ValueTask<bool> ExistsAsync(string key, CancellationToken ct = default) { ct.ThrowIfCancellationRequested(); return ValueTask.FromResult(Exists(key)); }
    }
}