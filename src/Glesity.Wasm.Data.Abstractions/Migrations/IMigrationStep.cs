namespace Glesity.Wasm.Data.Abstractions;

/// <summary>
/// Represents a declarative and imperative schema migration helper executed after table and column synchronization.
/// </summary>
public interface IMigrationStep
{
    /// <summary>Executes an arbitrary raw SQL statement within the migration transaction.</summary>
    void ExecuteSql(string sql);

    /// <summary>Adds a column to the target table if a column with the specified name does not already exist.</summary>
    void AddColumnIfMissing(string columnName, string columnDefinition);

    /// <summary>Creates an index on the target table if an index with the specified name does not already exist.</summary>
    void CreateIndexIfMissing(string indexName, string columnsSql, bool isUnique = false);

    /// <summary>
    /// Executes <paramref name="action"/> at most once for the given <paramref name="migrationId"/>,
    /// recording completion in the driver's migration history table.
    /// </summary>
    void RunOnce(string migrationId, Action action);
}