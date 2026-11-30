namespace Glesity.Wasm.Data.Abstractions;

/// <summary>
/// Thrown when opening a database file fails, a WASI preopened directory is inaccessible, or a network connection is lost.
/// </summary>
public class WasmDataConnectionException : WasmDataException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="WasmDataConnectionException"/> class.
    /// </summary>
    public WasmDataConnectionException()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="WasmDataConnectionException"/> class with a specified error message.
    /// </summary>
    public WasmDataConnectionException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="WasmDataConnectionException"/> class with a specified error message and inner exception.
    /// </summary>
    public WasmDataConnectionException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="WasmDataConnectionException"/> class with a specified error message and driver error codes.
    /// </summary>
    public WasmDataConnectionException(string message, int errorCode, string? providerErrorCode = null)
        : base(message, errorCode, providerErrorCode)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="WasmDataConnectionException"/> class with a specified error message, driver error codes, and inner exception.
    /// </summary>
    public WasmDataConnectionException(string message, int errorCode, Exception innerException, string? providerErrorCode = null)
        : base(message, errorCode, innerException, providerErrorCode)
    {
    }
}