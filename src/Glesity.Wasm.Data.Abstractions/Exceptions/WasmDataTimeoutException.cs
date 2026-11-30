namespace Glesity.Wasm.Data.Abstractions;

/// <summary>
/// Thrown when a database lock wait or command execution exceeds its configured timeout (e.g., <c>SQLITE_BUSY</c>).
/// </summary>
public class WasmDataTimeoutException : WasmDataException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="WasmDataTimeoutException"/> class.
    /// </summary>
    public WasmDataTimeoutException()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="WasmDataTimeoutException"/> class with a specified error message.
    /// </summary>
    public WasmDataTimeoutException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="WasmDataTimeoutException"/> class with a specified error message and inner exception.
    /// </summary>
    public WasmDataTimeoutException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="WasmDataTimeoutException"/> class with a specified error message and driver error codes.
    /// </summary>
    public WasmDataTimeoutException(string message, int errorCode, string? providerErrorCode = null)
        : base(message, errorCode, providerErrorCode)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="WasmDataTimeoutException"/> class with a specified error message, driver error codes, and inner exception.
    /// </summary>
    public WasmDataTimeoutException(string message, int errorCode, Exception innerException, string? providerErrorCode = null)
        : base(message, errorCode, innerException, providerErrorCode)
    {
    }
}