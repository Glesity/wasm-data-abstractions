namespace Glesity.Wasm.Data.Abstractions;

/// <summary>
/// Represents an imperative schema migration step executed when upgrading database versions.
/// </summary>
public interface IMigrationStep
{
    /// <summary>
    /// Gets the schema version prior to executing this migration step.
    /// </summary>
    int FromVersion { get; }

    /// <summary>
    /// Gets the target schema version after executing this migration step.
    /// </summary>
    int ToVersion { get; }

    /// <summary>
    /// Executes an arbitrary raw SQL statement within the migration transaction.
    /// </summary>
    /// <param name="sql">The SQL command text to execute.</param>
    void ExecuteSql(string sql);

    /// <summary>
    /// Adds a column to the target table if a column with the specified name does not already exist.
    /// </summary>
    /// <param name="columnName">The name of the column to add.</param>
    /// <param name="columnDefinition">The SQL column type and constraints (e.g., <c>"INTEGER NOT NULL DEFAULT 0"</c>).</param>
    void AddColumnIfMissing(string columnName, string columnDefinition);

    /// <summary>
    /// Creates an index on the target table if an index with the specified name does not already exist.
    /// </summary>
    /// <param name="indexName">The name of the index to create.</param>
    /// <param name="columnsSql">The comma-separated SQL column list (e.g., <c>"owner_id"</c> or <c>"world_id, invite_code"</c>).</param>
    /// <param name="isUnique">Whether to create a <c>UNIQUE</c> index.</param>
    void CreateIndexIfMissing(string indexName, string columnsSql, bool isUnique = false);
}