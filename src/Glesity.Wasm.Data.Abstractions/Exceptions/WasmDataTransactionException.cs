namespace Glesity.Wasm.Data.Abstractions;

/// <summary>
/// Thrown when an invalid transaction operation or state transition occurs (e.g., committing or rolling back an already completed transaction).
/// </summary>
public class WasmDataTransactionException : WasmDataException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="WasmDataTransactionException"/> class.
    /// </summary>
    public WasmDataTransactionException()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="WasmDataTransactionException"/> class with a specified error message.
    /// </summary>
    public WasmDataTransactionException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="WasmDataTransactionException"/> class with a specified error message and inner exception.
    /// </summary>
    public WasmDataTransactionException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="WasmDataTransactionException"/> class with a specified error message and driver error codes.
    /// </summary>
    public WasmDataTransactionException(string message, int errorCode, string? providerErrorCode = null)
        : base(message, errorCode, providerErrorCode)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="WasmDataTransactionException"/> class with a specified error message, driver error codes, and inner exception.
    /// </summary>
    public WasmDataTransactionException(string message, int errorCode, Exception innerException, string? providerErrorCode = null)
        : base(message, errorCode, innerException, providerErrorCode)
    {
    }
}