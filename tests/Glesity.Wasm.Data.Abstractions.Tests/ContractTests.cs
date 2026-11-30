using System.Text.Json.Serialization;

namespace Glesity.Wasm.Data.Abstractions.Tests;

public sealed class ContractTests
{
    [Fact]
    public void Attributes_Validate_Arguments_And_Store_Metadata()
    {
        var entity = new DataEntityAttribute("player_homes") { Schema = "public" };
        Assert.Equal("player_homes", entity.TableName);
        Assert.Equal("public", entity.Schema);

        Assert.Throws<ArgumentNullException>(() => new DataEntityAttribute(null!));
        Assert.Throws<ArgumentException>(() => new DataEntityAttribute("   "));
        Assert.Throws<ArgumentException>(() => entity.Schema = "  ");

        var pk = new PrimaryKeyAttribute { AutoIncrement = true };
        Assert.True(pk.AutoIncrement);

        var col = new ColumnAttribute("custom_name") { IsUnique = true, MaxLength = 64 };
        Assert.Equal("custom_name", col.Name);
        Assert.True(col.IsUnique);
        Assert.Equal(64, col.MaxLength);
        Assert.Throws<ArgumentOutOfRangeException>(() => col.MaxLength = 0);
        Assert.Throws<ArgumentOutOfRangeException>(() => col.MaxLength = -5);
        Assert.Throws<ArgumentException>(() => new ColumnAttribute(""));

        var idx = new IndexAttribute("idx_custom") { IsUnique = true };
        Assert.Equal("idx_custom", idx.Name);
        Assert.True(idx.IsUnique);
        Assert.Throws<ArgumentException>(() => new IndexAttribute(" "));

        var flatten = new FlattenAttribute { Prefix = "spawn" };
        Assert.Equal("spawn", flatten.Prefix);
        Assert.Throws<ArgumentException>(() => flatten.Prefix = "");

        var jsonCol = new JsonColumnAttribute(typeof(TestJsonContext));
        Assert.Equal(typeof(TestJsonContext), jsonCol.SerializerContextType);
        Assert.Throws<ArgumentNullException>(() => new JsonColumnAttribute(null!));
        Assert.Throws<ArgumentException>(() => new JsonColumnAttribute(typeof(string)));

        var converterAttr = new ValueConverterAttribute(typeof(TestPlayerIdConverter));
        Assert.Equal(typeof(TestPlayerIdConverter), converterAttr.ConverterType);
        Assert.Throws<ArgumentNullException>(() => new ValueConverterAttribute(null!));
        Assert.Throws<ArgumentException>(() => new ValueConverterAttribute(typeof(int)));
    }

    [Fact]
    public void ValueConverter_RoundTrips_Domain_Model()
    {
        IValueConverter<TestPlayerId, Guid> converter = default(TestPlayerIdConverter);
        var original = new TestPlayerId(Guid.NewGuid());

        var providerValue = converter.ToProvider(original);
        var restored = converter.FromProvider(providerValue);

        Assert.Equal(original, restored);
    }

    [Fact]
    public void Exceptions_Preserve_ErrorCode_ProviderErrorCode_And_Hierarchy()
    {
        var inner = new InvalidOperationException("inner");
        var conflict = new WasmDataConflictException("Duplicate key", 19, inner, "SQLITE_CONSTRAINT_UNIQUE");

        Assert.IsAssignableFrom<WasmDataConstraintException>(conflict);
        Assert.IsAssignableFrom<WasmDataException>(conflict);
        Assert.Equal(19, conflict.ErrorCode);
        Assert.Equal("SQLITE_CONSTRAINT_UNIQUE", conflict.ProviderErrorCode);
        Assert.Same(inner, conflict.InnerException);

        var connEx = new WasmDataConnectionException("Cannot open file", 14, "SQLITE_CANTOPEN");
        Assert.Equal(14, connEx.ErrorCode);
        Assert.Equal("SQLITE_CANTOPEN", connEx.ProviderErrorCode);

        var timeoutEx = new WasmDataTimeoutException("Database is locked", 5, "SQLITE_BUSY");
        Assert.Equal(5, timeoutEx.ErrorCode);
        Assert.Equal("SQLITE_BUSY", timeoutEx.ProviderErrorCode);

        var txEx = new WasmDataTransactionException("Already committed", 1, "TX_COMPLETED");
        Assert.Equal(1, txEx.ErrorCode);
        Assert.Equal("TX_COMPLETED", txEx.ProviderErrorCode);
    }

    [Fact]
    public void MigrationStep_Tracks_Applied_Schema_Changes_And_RunOnce()
    {
        IMigrationStep step = new FakeMigrationStep();

        step.AddColumnIfMissing("rating", "INTEGER NOT NULL DEFAULT 0");
        step.CreateIndexIfMissing("idx_players_rating", "rating", isUnique: false);
        step.ExecuteSql("UPDATE players SET rating = 100;");

        var runCount = 0;
        step.RunOnce("seed-default-rating", () => runCount++);
        step.RunOnce("seed-default-rating", () => runCount++);

        var fake = (FakeMigrationStep)step;
        Assert.Equal(3, fake.ExecutedCommands.Count);
        Assert.Equal(1, runCount);
    }

    [Fact]
    public async Task WasmQuery_Supports_Lambda_Fallback_And_Sql_Descriptors()
    {
        var db = new FakeSqlDatabase();
        var itemRepo = new InMemorySqlRepository<TestItem, int>(x => x.Id);
        var tagRepo = new InMemorySqlRepository<TestTagStruct, string>(x => x.Key);

        await using var ctx = new TestUnifiedDbContext(db, itemRepo, tagRepo);
        ctx.Items.AddRange([
            new TestItem(1, "Apple"),
            new TestItem(2, "Banana"),
            new TestItem(3, "Avocado"),
            new TestItem(4, "Apricot")
        ]);
        await ctx.SaveChangesAsync();

        // 1. In-memory lambda fallback (works even without source-generated interceptors)
        var aItems = await ctx.Items
            .Where(x => x.Name.StartsWith('A'))
            .OrderByDescending(x => x.Id)
            .Skip(1)
            .Take(2)
            .ToListAsync();

        Assert.Equal([3, 1], aItems.Select(x => x.Id));

        var firstSync = ctx.Items
            .Where(x => x.Name.StartsWith('B'))
            .FirstOrDefault();
        Assert.Equal(2, firstSync?.Id);

        // 2. Pre-translated SQL descriptors emitted by C# Interceptors
        var sqlQuery = new WasmQuery<TestItem>()
            .WhereSql(new SqlCondition("name", SqlOperator.Like, "A%"))
            .OrderBySql(new SqlSort("id", descending: true))
            .Skip(0)
            .Take(5);

        Assert.False(sqlQuery.HasClientSideEvaluation);
        Assert.Single(sqlQuery.Conditions);
        Assert.Equal("name", sqlQuery.Conditions[0].ColumnName);
        Assert.Equal(SqlOperator.Like, sqlQuery.Conditions[0].Operator);
        Assert.Single(sqlQuery.Sorts);
        Assert.True(sqlQuery.Sorts[0].Descending);
    }

    [Fact]
    public async Task Unified_WasmDbContext_Supports_Sync_And_Async_Operations_And_Structs()
    {
        var db = new FakeSqlDatabase();
        var itemRepo = new InMemorySqlRepository<TestItem, int>(x => x.Id);
        var tagRepo = new InMemorySqlRepository<TestTagStruct, string>(x => x.Key);

        await using var ctx = new TestUnifiedDbContext(db, itemRepo, tagRepo);
        await ctx.MigrateAllAsync();
        Assert.True(itemRepo.IsMigrated);
        Assert.True(tagRepo.IsMigrated);

        ctx.Items.Add(new TestItem(1, "Sword"));
        ctx.Items.Update(new TestItem(2, "Shield"));
        ctx.Tags.Add(new TestTagStruct("tier", "legendary"));
        Assert.True(ctx.HasChanges);

        var affected = ctx.SaveChanges();
        Assert.Equal(3, affected);
        Assert.False(ctx.HasChanges);
        Assert.Equal(1, db.TransactionCount);
        Assert.Equal(2, ctx.Items.Count());
        Assert.Single(await ctx.Tags.ToListAsync());

        ctx.Items.Remove(new TestItem(1, "Sword"));
        ctx.DiscardChanges();
        Assert.False(ctx.HasChanges);

        ctx.Items.RemoveByKey(1);
        Assert.Equal(1, await ctx.SaveChangesAsync());
        Assert.Equal(1, ctx.Items.Count());
    }

    [Fact]
    public async Task Unified_Repository_And_KeyValueStore_Default_Methods_Work()
    {
        ISqlRepository<TestItem, int> repo = new InMemorySqlRepository<TestItem, int>(x => x.Id);
        await repo.InsertRangeAsync([new TestItem(1, "A"), new TestItem(2, "B"), new TestItem(3, "C")]);

        Assert.Equal(3, await repo.CountAsync());
        Assert.True(await repo.ExistsAsync(2));
        Assert.Equal("B", (await repo.FindAsync(2))?.Name);

        var page = await repo.PageAsync(offset: 1, limit: 1);
        Assert.Single(page);
        Assert.Equal(2, page[0].Id);

        var streamed = new List<TestItem>();
        await foreach (var item in repo.StreamAllAsync())
            streamed.Add(item);
        Assert.Equal(3, streamed.Count);

        Assert.Equal(2, await repo.DeleteRangeAsync([1, 3, 99]));
        Assert.Equal(1, repo.Count());

        IKeyValueStore<string, string> kv = new InMemoryKeyValueStore<string, string>();
        await kv.SetManyAsync([new KeyValuePair<string, string>("k1", "v1"), new KeyValuePair<string, string>("k2", "v2")]);
        Assert.True(await kv.ExistsAsync("k1"));
        Assert.Equal("v1", await kv.GetAsync("k1"));

        var many = await kv.GetManyAsync(["k1", "k2", "missing"]);
        Assert.Equal(2, many.Count);
        Assert.Equal(2, await kv.DeleteManyAsync(["k1", "k2", "missing"]));
    }

    private readonly record struct TestPlayerId(Guid Value);

    [DefaultValueConverter]
    private readonly struct TestPlayerIdConverter : IValueConverter<TestPlayerId, Guid>
    {
        public Guid ToProvider(TestPlayerId value) => value.Value;
        public TestPlayerId FromProvider(Guid value) => new(value);
    }

    private sealed class TestJsonContext : JsonSerializerContext
    {
        public TestJsonContext() : base(null) { }
        protected override System.Text.Json.JsonSerializerOptions? GeneratedSerializerOptions => null;
        public override System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(Type type) => null;
    }

    private sealed class FakeMigrationStep : IMigrationStep
    {
        private readonly HashSet<string> _appliedIds = [];
        public List<string> ExecutedCommands { get; } = [];

        public void AddColumnIfMissing(string columnName, string columnDefinition) =>
            ExecutedCommands.Add($"ADD COLUMN {columnName} {columnDefinition}");

        public void CreateIndexIfMissing(string indexName, string columnsSql, bool isUnique = false) =>
            ExecutedCommands.Add($"CREATE {(isUnique ? "UNIQUE " : "")}INDEX {indexName} ON ({columnsSql})");

        public void ExecuteSql(string sql) => ExecutedCommands.Add(sql);

        public void RunOnce(string migrationId, Action action)
        {
            if (_appliedIds.Add(migrationId))
                action();
        }
    }

    private sealed record TestItem(int Id, string Name);
    private readonly record struct TestTagStruct(string Key, string Value);

    private sealed class TestUnifiedDbContext : WasmDbContext
    {
        public TestUnifiedDbContext(
            ISqlDatabase db,
            ISqlRepository<TestItem, int> items,
            ISqlRepository<TestTagStruct, string> tags) : base(db)
        {
            Items = RegisterSet(items, static x => x.Id);
            Tags = RegisterSet(tags, static x => x.Key);
        }

        public WasmDbSet<TestItem, int> Items { get; }
        public WasmDbSet<TestTagStruct, string> Tags { get; }
    }

    private sealed class FakeSqlDatabase : ISqlDatabase
    {
        public int TransactionCount { get; private set; }
        public void Execute(string sql) { }
        public IDataTransaction BeginTransaction() => new NoopTransaction();
        public void InTransaction(Action action) { TransactionCount++; action(); }
        public T InTransaction<T>(Func<T> func) { TransactionCount++; return func(); }
        public void Dispose() { }

        private sealed class NoopTransaction : IDataTransaction
        {
            public bool IsCompleted { get; private set; }
            public void Commit() => IsCompleted = true;
            public void Rollback() => IsCompleted = true;
            public void Dispose() => IsCompleted = true;
        }
    }

    private sealed class InMemorySqlRepository<TEntity, TKey>(Func<TEntity, TKey> keySelector)
        : ISqlRepository<TEntity, TKey> where TKey : notnull
    {
        private readonly Dictionary<TKey, TEntity> _store = [];
        public bool IsMigrated { get; private set; }

        public void EnsureCreated() { }
        public void Migrate(Action<IMigrationStep>? customSteps = null) => IsMigrated = true;
        public void Insert(TEntity entity) => _store.Add(keySelector(entity), entity);
        public void InsertIgnore(TEntity entity) => _store.TryAdd(keySelector(entity), entity);
        public void Upsert(TEntity entity) => _store[keySelector(entity)] = entity;
        public void InsertRange(IEnumerable<TEntity> entities) { foreach (var e in entities) Insert(e); }
        public TEntity? Find(TKey key) => _store.TryGetValue(key, out var val) ? val : default;
        public bool Exists(TKey key) => _store.ContainsKey(key);
        public bool Delete(TKey key) => _store.Remove(key);
        public List<TEntity> All() => [.. _store.Values];
        public long Count() => _store.Count;
    }

    private sealed class InMemoryKeyValueStore<TKey, TValue> : IKeyValueStore<TKey, TValue>
        where TKey : notnull
    {
        private readonly Dictionary<TKey, TValue> _store = [];

        public TValue? Get(TKey key) => _store.TryGetValue(key, out var value) ? value : default;
        public void Set(TKey key, TValue value, TimeSpan? ttl = null) => _store[key] = value;
        public bool Delete(TKey key) => _store.Remove(key);
        public bool Exists(TKey key) => _store.ContainsKey(key);
    }
}