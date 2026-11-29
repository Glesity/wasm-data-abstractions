namespace Glesity.Wasm.Data.Abstractions;

/// <summary>
/// Represents an imperative schema migration step executed when upgrading database versions.
/// </summary>
public interface IMigrationStep
{
    int FromVersion { get; }
    int ToVersion { get; }
    void ExecuteSql(string sql);
    void AddColumnIfMissing(string columnName, string columnDefinition);
    void CreateIndexIfMissing(string indexName, string columnsSql, bool isUnique = false);
}