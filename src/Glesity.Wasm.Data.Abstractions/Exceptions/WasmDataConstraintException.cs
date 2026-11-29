namespace Glesity.Wasm.Data.Abstractions;

public sealed class WasmDataConstraintException : WasmDataException
{
    public string? ConstraintName { get; }

    public WasmDataConstraintException(string message, string? constraintName = null, string? errorCode = null)
        : base(message, errorCode, isTransient: false)
    {
        ConstraintName = constraintName;
    }

    public WasmDataConstraintException(string message, Exception innerException, string? constraintName = null, string? errorCode = null)
        : base(message, innerException, errorCode, isTransient: false)
    {
        ConstraintName = constraintName;
    }
}