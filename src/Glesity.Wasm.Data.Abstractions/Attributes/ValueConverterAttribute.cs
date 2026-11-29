namespace Glesity.Wasm.Data.Abstractions;

/// <summary>
/// Registers an <see cref="IValueConverter{TModel, TProvider}"/> implementation
/// at the assembly, entity, or property level.
/// </summary>
[AttributeUsage(
    AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Property,
    AllowMultiple = true)]
public sealed class ValueConverterAttribute(Type converterType) : Attribute
{
    public Type ConverterType { get; } = converterType;
}