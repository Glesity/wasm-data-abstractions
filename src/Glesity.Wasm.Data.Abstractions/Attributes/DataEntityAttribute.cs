namespace Glesity.Wasm.Data.Abstractions;

/// <summary>
/// Marks a class, record, or struct as a database entity for source-generated repository and context mapping.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = false, Inherited = false)]
public sealed class DataEntityAttribute : Attribute
{
    private string? _schema;

    /// <summary>
    /// Gets the database table name.
    /// </summary>
    public string TableName { get; }

    /// <summary>
    /// Gets or sets the optional database schema name (e.g., <c>public</c> for PostgreSQL).
    /// </summary>
    public string? Schema
    {
        get => _schema;
        set
        {
            if (value is not null)
                ValidationHelpers.ThrowIfNullOrWhiteSpace(value, nameof(Schema));
            _schema = value;
        }
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="DataEntityAttribute"/> class.
    /// </summary>
    /// <param name="tableName">The non-empty database table name.</param>
    public DataEntityAttribute(string tableName)
    {
        ValidationHelpers.ThrowIfNullOrWhiteSpace(tableName, nameof(tableName));
        TableName = tableName;
    }
}