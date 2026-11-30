using System.Diagnostics.CodeAnalysis;

namespace Glesity.Wasm.Data.Abstractions;

internal static class ValidationHelpers
{
    public static void ThrowIfNullOrWhiteSpace(string? value, string paramName)
    {
        if (value is null)
            throw new ArgumentNullException(paramName);

        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Value cannot be empty or whitespace.", paramName);
    }

    public static bool IsAssignableToTypeName(Type type, string baseTypeFullName)
    {
        for (var current = type; current is not null; current = current.BaseType)
        {
            if (current.FullName == baseTypeFullName)
                return true;
        }
        return false;
    }

    public static bool ImplementsOpenGenericInterface(
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.Interfaces)] Type type,
        Type openGenericInterface)
    {
        foreach (var iface in type.GetInterfaces())
        {
            if (iface.IsGenericType && iface.GetGenericTypeDefinition() == openGenericInterface)
                return true;
        }
        return false;
    }
}