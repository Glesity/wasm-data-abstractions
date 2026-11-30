namespace Glesity.Wasm.Data.Abstractions.Tests;

public sealed class RepositoryContractTests
{
    [Fact]
    public void SqlRepository_Default_Page_Query_And_DeleteRange_Work_On_Empty_And_Populated_Stores()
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

        var queried = repo.Query(new WasmQuery<TestItem>().Skip(2).Take(1));
        Assert.Equal(["C"], queried.Select(x => x.Name));

        Assert.Throws<ArgumentOutOfRangeException>(() => repo.Page(-1, 5));
        Assert.Throws<ArgumentOutOfRangeException>(() => repo.Page(0, -1));

        var deleted = repo.DeleteRange([2, 4, 99]);
        Assert.Equal(2, deleted);
        Assert.Equal(2L, repo.Count());
    }

    [Fact]
    public async Task SqlRepository_Supports_Async_DIM_PageAsync_QueryAsync_StreamAllAsync_And_Cancellation()
    {
        ISqlRepository<TestItem, int> repo = new InMemorySqlRepo();
        await repo.InsertRangeAsync([
            new TestItem(1, "One"),
            new TestItem(2, "Two"),
            new TestItem(3, "Three")
        ]);

        var page = await repo.PageAsync(1, 2);
        Assert.Equal(["Two", "Three"], page.Select(x => x.Name));

        var queried = await repo.QueryAsync(new WasmQuery<TestItem>().Skip(1).Take(1));
        Assert.Equal(["Two"], queried.Select(x => x.Name));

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
    public async Task KeyValueStore_Supports_Sync_And_Async_Batch_Operations_And_Cancellation()
    {
        IKeyValueStore<string, int> kv = new InMemoryKvStore();
        kv.SetMany([
            new KeyValuePair<string, int>("k1", 10),
            new KeyValuePair<string, int>("k2", 20),
            new KeyValuePair<string, int>("k3", 30)
        ], TimeSpan.FromMinutes(5));

        var batch = kv.GetMany(["k1", "k3", "missing"]);
        Assert.Equal(2, batch.Count);
        Assert.Equal(10, batch["k1"]);
        Assert.Equal(30, batch["k3"]);

        Assert.Equal(2, kv.DeleteMany(["k1", "k2", "missing"]));
        Assert.False(kv.Exists("k1"));
        Assert.True(kv.Exists("k3"));

        await kv.SetManyAsync([
            new KeyValuePair<string, int>("a", 1),
            new KeyValuePair<string, int>("b", 2)
        ]);

        var asyncBatch = await kv.GetManyAsync(["a", "b"]);
        Assert.Equal(2, asyncBatch.Count);
        Assert.Equal(1, asyncBatch["a"]);
        Assert.Equal(2, asyncBatch["b"]);

        using var cts = new CancellationTokenSource();
        cts.Cancel();
        await Assert.ThrowsAsync<OperationCanceledException>(() =>
            kv.DeleteManyAsync(["a"], cts.Token).AsTask());
    }

    private sealed record TestItem(int Id, string Name);

    private sealed class InMemorySqlRepo : ISqlRepository<TestItem, int>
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
    }

    private sealed class InMemoryKvStore : IKeyValueStore<string, int>
    {
        private readonly Dictionary<string, int> _data = [];

        public int Get(string key) => _data.GetValueOrDefault(key);
        public void Set(string key, int value, TimeSpan? ttl = null) => _data[key] = value;
        public bool Delete(string key) => _data.Remove(key);
        public bool Exists(string key) => _data.ContainsKey(key);
    }
}