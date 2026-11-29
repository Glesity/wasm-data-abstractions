namespace Glesity.Wasm.Data.Abstractions;

/// <summary>
/// Defines a conversion between a domain/host type and a database-compatible storage type.
/// Implement on a <c>readonly struct</c> for zero-allocation AOT execution.
/// </summary>
public interface IValueConverter<TModel, TProvider>
{
    TProvider ToProvider(TModel value);
    TModel FromProvider(TProvider value);
}