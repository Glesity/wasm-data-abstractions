namespace Glesity.Wasm.Data.Abstractions;

/// <summary>
/// Excludes a property from database column mapping.
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter, AllowMultiple = false, Inherited = false)]
public sealed class IgnoreAttribute : Attribute
{
}