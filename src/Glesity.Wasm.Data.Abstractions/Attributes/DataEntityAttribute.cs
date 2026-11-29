namespace Glesity.Wasm.Data.Abstractions;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, Inherited = false, AllowMultiple = false)]
public sealed class DataEntityAttribute : Attribute
{
    public string Name { get; }

    public string? Schema { get; set; }

    public DataEntityAttribute(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Entity name cannot be empty.", nameof(name));

        Name = name;
    }
}