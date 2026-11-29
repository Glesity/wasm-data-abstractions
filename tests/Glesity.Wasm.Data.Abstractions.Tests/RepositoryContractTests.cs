using Glesity.Wasm.Data.Abstractions;
using Xunit;

namespace Glesity.Wasm.Data.Abstractions.Tests;

public sealed class RepositoryContractTests
{
    private sealed record TestPlayer(Guid Id, string Name, double Balance);

    private sealed class InMemorySqlRepository : ISqlRepository<TestPlayer, Guid>, IAsyncSqlRepository<TestPlayer, Guid>
    {
        private readonly Dictionary<Guid, TestPlayer> _store = new();
        public bool TableCreated { get; private set; }

        public void EnsureCreated() => TableCreated = true;

        public ValueTask EnsureCreatedAsync(CancellationToken cancellationToken = default)
        {
            TableCreated = true;
            return ValueTask.CompletedTask;
        }

        public TestPlayer? Find(Guid key) => _store.TryGetValue(key, out var value) ? value : null;

        public ValueTask<TestPlayer?> FindAsync(Guid key, CancellationToken cancellationToken = default) =>
            ValueTask.FromResult(Find(key));

        public bool Exists(Guid key) => _store.ContainsKey(key);

        public ValueTask<bool> ExistsAsync(Guid key, CancellationToken cancellationToken = default) =>
            ValueTask.FromResult(Exists(key));

        public void Upsert(TestPlayer entity) => _store[entity.Id] = entity;

        public ValueTask UpsertAsync(TestPlayer entity, CancellationToken cancellationToken = default)
        {
            Upsert(entity);
            return ValueTask.CompletedTask;
        }

        public void InsertIgnore(TestPlayer entity) => _store.TryAdd(entity.Id, entity);

        public ValueTask InsertIgnoreAsync(TestPlayer entity, CancellationToken cancellationToken = default)
        {
            InsertIgnore(entity);
            return ValueTask.CompletedTask;
        }

        public bool Delete(Guid key) => _store.Remove(key);

        public ValueTask<bool> DeleteAsync(Guid key, CancellationToken cancellationToken = default) =>
            ValueTask.FromResult(Delete(key));

        public long Count() => _store.Count;

        public ValueTask<long> CountAsync(CancellationToken cancellationToken = default) =>
            ValueTask.FromResult(Count());

        public List<TestPlayer> All() => [.. _store.Values];

        public ValueTask<List<TestPlayer>> AllAsync(CancellationToken cancellationToken = default) =>
            ValueTask.FromResult(All());
    }

    [Fact]
    public void SyncSqlRepository_ImplementsKeyValueStorePolymorphically()
    {
        var repo = new InMemorySqlRepository();
        ISqlRepository<TestPlayer, Guid> sqlRepo = repo;
        IKeyValueStore<TestPlayer, Guid> kvStore = sqlRepo;

        sqlRepo.EnsureCreated();
        Assert.True(repo.TableCreated);

        var id = Guid.NewGuid();
        var alice = new TestPlayer(id, "Alice", 100.0);

        kvStore.Upsert(alice);
        Assert.True(kvStore.Exists(id));
        Assert.Equal(alice, kvStore.Find(id));

        sqlRepo.InsertIgnore(alice with { Balance = 999.0 });
        Assert.Equal(100.0, kvStore.Find(id)!.Balance);
        Assert.Equal(1, sqlRepo.Count());
        Assert.Single(sqlRepo.All());

        Assert.True(kvStore.Delete(id));
        Assert.False(kvStore.Exists(id));
    }

    [Fact]
    public async Task AsyncSqlRepository_ImplementsAsyncKeyValueStorePolymorphically()
    {
        IAsyncSqlRepository<TestPlayer, Guid> asyncSql = new InMemorySqlRepository();
        IAsyncKeyValueStore<TestPlayer, Guid> asyncKv = asyncSql;

        await asyncSql.EnsureCreatedAsync();

        var id = Guid.NewGuid();
        var bob = new TestPlayer(id, "Bob", 250.5);

        await asyncKv.UpsertAsync(bob);
        Assert.True(await asyncKv.ExistsAsync(id));
        Assert.Equal(bob, await asyncKv.FindAsync(id));
        Assert.Equal(1L, await asyncSql.CountAsync());

        Assert.True(await asyncKv.DeleteAsync(id));
        Assert.Null(await asyncKv.FindAsync(id));
    }
}