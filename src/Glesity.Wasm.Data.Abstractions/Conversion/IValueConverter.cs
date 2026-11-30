namespace Glesity.Wasm.Data.Abstractions;

/// <summary>
/// Defines a bidirectional conversion between a domain model type and a supported database storage primitive.
/// </summary>
/// <typeparam name="TModel">The domain type used in the C# entity model.</typeparam>
/// <typeparam name="TProvider">The underlying primitive type stored in the database (e.g., <see cref="string"/>, <see cref="long"/>, <see cref="Guid"/>).</typeparam>
public interface IValueConverter<TModel, TProvider>
{
    /// <summary>
    /// Converts a domain model value into its database storage representation.
    /// </summary>
    TProvider ToProvider(TModel value);

    /// <summary>
    /// Restores a domain model value from its database storage representation.
    /// </summary>
    TModel FromProvider(TProvider value);
}