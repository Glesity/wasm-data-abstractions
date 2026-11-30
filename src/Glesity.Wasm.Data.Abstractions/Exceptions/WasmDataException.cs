namespace Glesity.Wasm.Data.Abstractions;

/// <summary>
/// Serves as the base exception for all data access drivers in the Glesity WASI ecosystem.
/// </summary>
public class WasmDataException : Exception
{
    /// <summary>
    /// Gets the numeric driver error code (e.g., SQLite result code).
    /// </summary>
    public int ErrorCode { get; }

    /// <summary>
    /// Gets the raw provider-specific error code (e.g., <c>"SQLITE_CONSTRAINT_UNIQUE"</c> or PostgreSQL SQLSTATE <c>"23505"</c>).
    /// </summary>
    public string? ProviderErrorCode { get; init; }

    /// <summary>
    /// Initializes a new instance of the <see cref="WasmDataException"/> class.
    /// </summary>
    public WasmDataException()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="WasmDataException"/> class with a specified error message.
    /// </summary>
    public WasmDataException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="WasmDataException"/> class with a specified error message and inner exception.
    /// </summary>
    public WasmDataException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="WasmDataException"/> class with a specified error message and driver error codes.
    /// </summary>
    public WasmDataException(string message, int errorCode, string? providerErrorCode = null)
        : base(message)
    {
        ErrorCode = errorCode;
        ProviderErrorCode = providerErrorCode;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="WasmDataException"/> class with a specified error message, driver error codes, and inner exception.
    /// </summary>
    public WasmDataException(string message, int errorCode, Exception innerException, string? providerErrorCode = null)
        : base(message, innerException)
    {
        ErrorCode = errorCode;
        ProviderErrorCode = providerErrorCode;
    }
}