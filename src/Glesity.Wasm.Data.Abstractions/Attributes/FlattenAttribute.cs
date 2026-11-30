namespace Glesity.Wasm.Data.Abstractions;

/// <summary>
/// Expands the fields or properties of a <see langword="struct"/> or <see langword="struct?"/> into individual table columns.
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter, AllowMultiple = false, Inherited = false)]
public sealed class FlattenAttribute : Attribute
{
    private string? _prefix;

    /// <summary>
    /// Gets or sets the column name prefix. If <see langword="null"/>, the <c>snake_case</c> property name is used.
    /// </summary>
    public string? Prefix
    {
        get => _prefix;
        set
        {
            if (value is not null)
                ValidationHelpers.ThrowIfNullOrWhiteSpace(value, nameof(Prefix));
            _prefix = value;
        }
    }
}