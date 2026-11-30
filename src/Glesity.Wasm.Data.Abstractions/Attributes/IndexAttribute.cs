namespace Glesity.Wasm.Data.Abstractions;

/// <summary>
/// Declares a database index created during schema initialization and migrations.
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter, AllowMultiple = true, Inherited = false)]
public sealed class IndexAttribute : Attribute
{
    /// <summary>
    /// Gets the explicit index name, or <see langword="null"/> to auto-generate <c>idx_&lt;table&gt;_&lt;column&gt;</c>.
    /// </summary>
    public string? Name { get; }

    /// <summary>
    /// Gets or sets a value indicating whether the index enforces uniqueness (<c>CREATE UNIQUE INDEX</c>).
    /// </summary>
    public bool IsUnique { get; set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="IndexAttribute"/> class with an auto-generated index name.
    /// </summary>
    public IndexAttribute()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="IndexAttribute"/> class with an explicit index name.
    /// </summary>
    /// <param name="name">The non-empty index name.</param>
    public IndexAttribute(string name)
    {
        ValidationHelpers.ThrowIfNullOrWhiteSpace(name, nameof(name));
        Name = name;
    }
}