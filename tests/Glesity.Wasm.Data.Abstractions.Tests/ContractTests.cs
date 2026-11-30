namespace Glesity.Wasm.Data.Abstractions.Tests;

public sealed class ContractTests
{
    [Fact]
    public void SyncTransaction_RollsBack_On_Dispose_When_Uncommitted_And_Throws_On_Double_Complete()
    {
        var tx1 = new FakeTransaction();
        Assert.False(tx1.IsCompleted);
        tx1.Dispose();
        Assert.True(tx1.IsCompleted);
        Assert.True(tx1.WasRolledBack);
        Assert.False(tx1.WasCommitted);

        Assert.Throws<WasmDataTransactionException>(() => tx1.Commit());
        Assert.Throws<WasmDataTransactionException>(() => tx1.Rollback());

        var tx2 = new FakeTransaction();
        tx2.Commit();
        Assert.True(tx2.IsCompleted);
        Assert.True(tx2.WasCommitted);
        tx2.Dispose(); // Must not roll back after commit
        Assert.False(tx2.WasRolledBack);
    }

    [Fact]
    public async Task AsyncTransaction_RollsBack_On_DisposeAsync_When_Uncommitted_And_Respects_Cancellation()
    {
        var tx = new FakeAsyncTransaction();
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        await Assert.ThrowsAsync<OperationCanceledException>(() => tx.CommitAsync(cts.Token).AsTask());

        await tx.DisposeAsync();
        Assert.True(tx.IsCompleted);
        Assert.True(tx.WasRolledBack);
        await Assert.ThrowsAsync<WasmDataTransactionException>(() => tx.RollbackAsync().AsTask());
    }

    [Fact]
    public void MigrationStep_Tracks_Applied_Schema_Changes()
    {
        IMigrationStep step = new FakeMigrationStep(fromVersion: 1, toVersion: 2);
        Assert.Equal(1, step.FromVersion);
        Assert.Equal(2, step.ToVersion);

        step.AddColumnIfMissing("rating", "INTEGER NOT NULL DEFAULT 0");
        step.CreateIndexIfMissing("idx_players_rating", "rating", isUnique: false);
        step.ExecuteSql("UPDATE players SET rating = 100;");

        var fake = (FakeMigrationStep)step;
        Assert.Equal(3, fake.ExecutedCommands.Count);
    }

    [Fact]
    public void ValueConverter_RoundTrips_Domain_Type()
    {
        IValueConverter<PlayerRef, Guid> converter = default(PlayerRefConverter);
        var id = Guid.NewGuid();
        var model = new PlayerRef(id);

        var raw = converter.ToProvider(model);
        Assert.Equal(id, raw);

        var restored = converter.FromProvider(raw);
        Assert.Equal(model, restored);
    }

    private sealed class FakeTransaction : IDataTransaction
    {
        public bool IsCompleted { get; private set; }
        public bool WasCommitted { get; private set; }
        public bool WasRolledBack { get; private set; }

        public void Commit()
        {
            if (IsCompleted) throw new WasmDataTransactionException("Transaction already completed.");
            WasCommitted = true;
            IsCompleted = true;
        }

        public void Rollback()
        {
            if (IsCompleted) throw new WasmDataTransactionException("Transaction already completed.");
            WasRolledBack = true;
            IsCompleted = true;
        }

        public void Dispose()
        {
            if (!IsCompleted)
            {
                WasRolledBack = true;
                IsCompleted = true;
            }
        }
    }

    private sealed class FakeAsyncTransaction : IAsyncDataTransaction
    {
        public bool IsCompleted { get; private set; }
        public bool WasCommitted { get; private set; }
        public bool WasRolledBack { get; private set; }

        public ValueTask CommitAsync(CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (IsCompleted) throw new WasmDataTransactionException("Transaction already completed.");
            WasCommitted = true;
            IsCompleted = true;
            return default;
        }

        public ValueTask RollbackAsync(CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (IsCompleted) throw new WasmDataTransactionException("Transaction already completed.");
            WasRolledBack = true;
            IsCompleted = true;
            return default;
        }

        public ValueTask DisposeAsync()
        {
            if (!IsCompleted)
            {
                WasRolledBack = true;
                IsCompleted = true;
            }
            return default;
        }
    }

    private sealed class FakeMigrationStep(int fromVersion, int toVersion) : IMigrationStep
    {
        public int FromVersion { get; } = fromVersion;
        public int ToVersion { get; } = toVersion;
        public List<string> ExecutedCommands { get; } = [];

        public void AddColumnIfMissing(string columnName, string columnDefinition) =>
            ExecutedCommands.Add($"ADD COLUMN {columnName} {columnDefinition}");

        public void CreateIndexIfMissing(string indexName, string columnsSql, bool isUnique = false) =>
            ExecutedCommands.Add($"CREATE {(isUnique ? "UNIQUE " : "")}INDEX {indexName} ON ({columnsSql})");

        public void ExecuteSql(string sql) => ExecutedCommands.Add(sql);
    }

    private readonly record struct PlayerRef(Guid Id);

    private readonly struct PlayerRefConverter : IValueConverter<PlayerRef, Guid>
    {
        public Guid ToProvider(PlayerRef value) => value.Id;
        public PlayerRef FromProvider(Guid value) => new(value);
    }
}