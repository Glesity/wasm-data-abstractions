namespace Glesity.Wasm.Data.Abstractions;

/// <summary>
/// Thrown when a uniqueness conflict or optimistic concurrency serialization failure occurs during write operations.
/// </summary>
public class WasmDataConflictException : WasmDataConstraintException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="WasmDataConflictException"/> class.
    /// </summary>
    public WasmDataConflictException()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="WasmDataConflictException"/> class with a specified error message.
    /// </summary>
    public WasmDataConflictException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="WasmDataConflictException"/> class with a specified error message and inner exception.
    /// </summary>
    public WasmDataConflictException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="WasmDataConflictException"/> class with a specified error message and driver error codes.
    /// </summary>
    public WasmDataConflictException(string message, int errorCode, string? providerErrorCode = null)
        : base(message, errorCode, providerErrorCode)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="WasmDataConflictException"/> class with a specified error message, driver error codes, and inner exception.
    /// </summary>
    public WasmDataConflictException(string message, int errorCode, Exception innerException, string? providerErrorCode = null)
        : base(message, errorCode, innerException, providerErrorCode)
    {
    }
}