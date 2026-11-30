namespace Glesity.Wasm.Data.Abstractions;

/// <summary>
/// Thrown when a schema integrity constraint (<c>UNIQUE</c>, <c>PRIMARY KEY</c>, <c>NOT NULL</c>, <c>FOREIGN KEY</c>, or <c>CHECK</c>) is violated.
/// </summary>
public class WasmDataConstraintException : WasmDataException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="WasmDataConstraintException"/> class.
    /// </summary>
    public WasmDataConstraintException()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="WasmDataConstraintException"/> class with a specified error message.
    /// </summary>
    public WasmDataConstraintException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="WasmDataConstraintException"/> class with a specified error message and inner exception.
    /// </summary>
    public WasmDataConstraintException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="WasmDataConstraintException"/> class with a specified error message and driver error codes.
    /// </summary>
    public WasmDataConstraintException(string message, int errorCode, string? providerErrorCode = null)
        : base(message, errorCode, providerErrorCode)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="WasmDataConstraintException"/> class with a specified error message, driver error codes, and inner exception.
    /// </summary>
    public WasmDataConstraintException(string message, int errorCode, Exception innerException, string? providerErrorCode = null)
        : base(message, errorCode, innerException, providerErrorCode)
    {
    }
}