namespace Glesity.Wasm.Data.Abstractions;

/// <summary>
/// Configures how a property or constructor parameter is mapped to a database column.
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter, AllowMultiple = false, Inherited = false)]
public sealed class ColumnAttribute : Attribute
{
    private int _maxLength;

    /// <summary>
    /// Gets the explicit column name in the table, or <see langword="null"/> to use the <c>snake_case</c> property name.
    /// </summary>
    public string? Name { get; }

    /// <summary>
    /// Gets or sets a value indicating whether the column has a <c>UNIQUE</c> constraint.
    /// </summary>
    public bool IsUnique { get; set; }

    /// <summary>
    /// Gets or sets the maximum length for string or binary column values. Must be greater than zero.
    /// </summary>
    public int MaxLength
    {
        get => _maxLength;
        set
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(MaxLength), value, "MaxLength must be greater than zero.");
            _maxLength = value;
        }
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ColumnAttribute"/> class without overriding the column name.
    /// </summary>
    public ColumnAttribute()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ColumnAttribute"/> class with an explicit column name.
    /// </summary>
    /// <param name="name">The non-empty column name.</param>
    public ColumnAttribute(string name)
    {
        ValidationHelpers.ThrowIfNullOrWhiteSpace(name, nameof(name));
        Name = name;
    }
}