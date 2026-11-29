namespace Glesity.Wasm.Data.Abstractions;

public class WasmDataException : Exception
{
    public string? ErrorCode { get; }

    public bool IsTransient { get; }

    public WasmDataException(string message, string? errorCode = null, bool isTransient = false)
        : base(message)
    {
        ErrorCode = errorCode;
        IsTransient = isTransient;
    }

    public WasmDataException(string message, Exception innerException, string? errorCode = null, bool isTransient = false)
        : base(message, innerException)
    {
        ErrorCode = errorCode;
        IsTransient = isTransient;
    }
}