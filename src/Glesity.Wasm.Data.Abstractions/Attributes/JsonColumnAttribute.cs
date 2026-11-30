namespace Glesity.Wasm.Data.Abstractions;

/// <summary>
/// Serializes a complex property into a JSON column (<c>BLOB</c>, <c>TEXT</c>, or <c>JSONB</c>) using an AOT-compatible <c>JsonSerializerContext</c>.
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter, AllowMultiple = false, Inherited = false)]
public sealed class JsonColumnAttribute : Attribute
{
    /// <summary>
    /// Gets the type of the source-generated <c>System.Text.Json.Serialization.JsonSerializerContext</c>.
    /// </summary>
    public Type SerializerContextType { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="JsonColumnAttribute"/> class.
    /// </summary>
    /// <param name="serializerContextType">A type deriving from <c>System.Text.Json.Serialization.JsonSerializerContext</c>.</param>
    public JsonColumnAttribute(Type serializerContextType)
    {
        if (serializerContextType is null)
            throw new ArgumentNullException(nameof(serializerContextType));

        if (!ValidationHelpers.IsAssignableToTypeName(serializerContextType, "System.Text.Json.Serialization.JsonSerializerContext"))
            throw new ArgumentException($"Type '{serializerContextType.FullName}' must inherit from System.Text.Json.Serialization.JsonSerializerContext.", nameof(serializerContextType));

        SerializerContextType = serializerContextType;
    }
}