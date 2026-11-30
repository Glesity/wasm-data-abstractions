namespace Glesity.Wasm.Data.Abstractions;

/// <summary>
/// Generates a <c>TopBy&lt;Property&gt;(int limit)</c> leaderboard query ordered by the annotated property.
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter, AllowMultiple = false, Inherited = false)]
public sealed class OrderByAttribute : Attribute
{
    /// <summary>
    /// Gets or sets a value indicating whether results are sorted in descending order (<c>DESC</c>). Defaults to <see langword="true"/>.
    /// </summary>
    public bool Descending { get; set; } = true;
}