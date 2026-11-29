namespace Glesity.Wasm.Data.Abstractions;

/// <summary>
/// Marks a property for generating <c>TopBy&lt;Property&gt;(int limit)</c> leaderboard queries.
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class OrderByAttribute : Attribute
{
    public bool Descending { get; set; } = true;
}