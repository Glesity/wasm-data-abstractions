namespace Glesity.Wasm.Data.Abstractions;

/// <summary>
/// Serializes a property as UTF-8 JSON using an AOT-safe <see cref="JsonSerializerContext"/>.
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class JsonColumnAttribute(Type jsonSerializerContextType) : Attribute
{
    public Type JsonSerializerContextType { get; } = jsonSerializerContextType;
}