namespace Glesity.Wasm.Data.Abstractions;

/// <summary>
/// Marks an <see cref="IValueConverter{TModel, TProvider}"/> implementation as a default converter
/// automatically discovered by source generators across the current and referenced assemblies.
/// </summary>
[AttributeUsage(AttributeTargets.Struct | AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public sealed class DefaultValueConverterAttribute : Attribute
{
}