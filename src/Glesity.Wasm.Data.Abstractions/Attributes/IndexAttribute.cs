namespace Glesity.Wasm.Data.Abstractions;

[AttributeUsage(AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
public sealed class IndexAttribute : Attribute
{
    public string? Name { get; }
    public bool IsUnique { get; set; }

    public IndexAttribute(string? name = null)
    {
        Name = name;
    }
}