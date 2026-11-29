namespace Glesity.Wasm.Data.Abstractions;

[AttributeUsage(AttributeTargets.Property, Inherited = false, AllowMultiple = false)]
public sealed class PrimaryKeyAttribute : Attribute
{
    public bool AutoIncrement { get; set; }
}