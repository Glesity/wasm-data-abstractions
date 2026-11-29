namespace Glesity.Wasm.Data.Abstractions;

/// <summary>
/// Flattens a struct or value object's public fields/properties into individual
/// prefixed columns (e.g., <c>pos_x</c>, <c>pos_y</c>, <c>pos_z</c>).
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class FlattenAttribute : Attribute
{
    public string? Prefix { get; set; }
}