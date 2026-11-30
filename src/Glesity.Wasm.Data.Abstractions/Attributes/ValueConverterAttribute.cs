using System.Diagnostics.CodeAnalysis;

namespace Glesity.Wasm.Data.Abstractions;

/// <summary>
/// Registers a custom <see cref="IValueConverter{TModel, TProvider}"/> to map a domain type to a database primitive.
/// </summary>
[AttributeUsage(
    AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Property | AttributeTargets.Parameter,
    AllowMultiple = true,
    Inherited = false)]
public sealed class ValueConverterAttribute : Attribute
{
    /// <summary>
    /// Gets the converter type implementing <see cref="IValueConverter{TModel, TProvider}"/>.
    /// </summary>
    [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.Interfaces)]
    public Type ConverterType { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="ValueConverterAttribute"/> class.
    /// </summary>
    /// <param name="converterType">A struct or class type implementing <see cref="IValueConverter{TModel, TProvider}"/>.</param>
    public ValueConverterAttribute([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.Interfaces)] Type converterType)
    {
        if (converterType is null)
            throw new ArgumentNullException(nameof(converterType));

        if (!ValidationHelpers.ImplementsOpenGenericInterface(converterType, typeof(IValueConverter<,>)))
            throw new ArgumentException($"Type '{converterType.FullName}' must implement IValueConverter<TModel, TProvider>.", nameof(converterType));

        ConverterType = converterType;
    }
}