# Glesity.Wasm.Data.Abstractions

[![NuGet](https://img.shields.io/nuget/vpre/Glesity.Wasm.Data.Abstractions.svg)](https://www.nuget.org/packages/Glesity.Wasm.Data.Abstractions)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)

Zero-reflection, NativeAOT-compatible (`wasi-wasm`) data attributes, repository contracts, exception hierarchy, and transaction interfaces shared across the **Glesity.Wasm** data ecosystem:

- **[`Glesity.Wasm.Sqlite`](https://github.com/Glesity/wasm-sqlite)** - Embedded SQLite driver with static `libsqlite3.a` linking.
- **`Glesity.Wasm.Postgresql`** - Async PostgreSQL driver over WASI sockets.
- **`Glesity.Wasm.Redis`** - Async Redis RESP client & hash repository over WASI sockets.

## Features

- **100% NativeAOT & Trimming Safe:** Built from the ground up with zero runtime reflection (`IsAotCompatible=true`, `EnableTrimAnalyzer=true`).
- **Source Generator Ready:** Multi-targeted for `netstandard2.0` (for Roslyn Incremental Source Generators) and `net11.0` (for WASI / .NET runtimes).
- **Unified Data Model:** Define an entity once with `[DataEntity]`, `[PrimaryKey]`, and `[Column]` and switch seamlessly between SQLite, PostgreSQL, and Redis repositories.

## Installation

~~~bash
dotnet add package Glesity.Wasm.Data.Abstractions --prerelease
~~~

## Quick Start

Define your entity using attributes from `Glesity.Wasm.Data.Abstractions`:

~~~csharp
using Glesity.Wasm.Data.Abstractions;

[DataEntity("player_accounts", Schema = "public")]
public sealed record PlayerAccount(
    [property: PrimaryKey] Guid PlayerId,
    [property: Column("player_name", MaxLength = 32), Index(IsUnique = true)] string Username,
    double Balance,
    bool IsBanned,
    DateTimeOffset LastLogin,
    [property: Ignore] string? TransientSessionToken = null
);
~~~

Write driver-agnostic application logic against `IKeyValueStore<TEntity, TKey>`, `IAsyncKeyValueStore<TEntity, TKey>`, `ISqlRepository<TEntity, TKey>`, or `IAsyncSqlRepository<TEntity, TKey>`:

~~~csharp
using Glesity.Wasm.Data.Abstractions;

public sealed class EconomyService(IAsyncKeyValueStore<PlayerAccount, Guid> accounts)
{
    public async ValueTask CreditAsync(Guid playerId, double amount, CancellationToken ct = default)
    {
        var account = await accounts.FindAsync(playerId, ct)
            ?? throw new InvalidOperationException("Player not found.");

        await accounts.UpsertAsync(account with { Balance = account.Balance + amount }, ct);
    }
}
~~~

## Provided Abstractions

### Attributes
| Attribute | Target | Description |
| :--- | :--- | :--- |
| `[DataEntity(name, Schema = ...)]` | `class`, `struct`, `record` | Maps a model to a SQL table or Redis key prefix. |
| `[PrimaryKey(AutoIncrement = ...)]` | `property` | Marks the primary key (SQL `PRIMARY KEY` or Redis key suffix). |
| `[Column(name, IsUnique = ..., MaxLength = ...)]` | `property` | Customizes the SQL column or Redis hash field name and constraints. |
| `[Index(name, IsUnique = ...)]` | `property` | Declares a database index created by `EnsureCreated()` / `EnsureCreatedAsync()`. |
| `[Ignore]` | `property` | Excludes a property from persistence mapping. |

### Repository & Transaction Contracts
- **`IKeyValueStore<TEntity, TKey>` / `IAsyncKeyValueStore<TEntity, TKey>`** - Core key-based CRUD (`Find`, `Exists`, `Upsert`, `Delete`) supported by SQLite, PostgreSQL, and Redis.
- **`ISqlRepository<TEntity, TKey>` / `IAsyncSqlRepository<TEntity, TKey>`** - Relational extensions (`EnsureCreated`, `InsertIgnore`, `Count`, `All`) implemented by SQLite and PostgreSQL generators.
- **`IDataTransaction` / `IAsyncDataTransaction`** - Explicit `Commit` / `Rollback` scopes.

### Exceptions
- **`WasmDataException`** - Base exception carrying driver `ErrorCode` and `IsTransient` hint.
- **`WasmDataConnectionException`** - Network, WASI socket timeout, or file open errors.
- **`WasmDataConstraintException`** - Primary key, unique, or foreign key constraint violations.
- **`WasmDataTransactionException`** - Transaction commit, rollback, or serialization conflicts.

## Building & Testing

~~~bash
just test
just pack
~~~

## License

MIT