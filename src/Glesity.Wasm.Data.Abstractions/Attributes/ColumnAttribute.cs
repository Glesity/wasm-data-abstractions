namespace Glesity.Wasm.Data.Abstractions;

[AttributeUsage(AttributeTargets.Property, Inherited = false, AllowMultiple = false)]
public sealed class ColumnAttribute : Attribute
{
    public string Name { get; }
    public bool IsUnique { get; set; }
    public int MaxLength { get; set; }

    public ColumnAttribute(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Column name cannot be empty.", nameof(name));

        Name = name;
    }
}