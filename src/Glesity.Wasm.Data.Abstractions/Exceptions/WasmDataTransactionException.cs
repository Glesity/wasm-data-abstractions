namespace Glesity.Wasm.Data.Abstractions;

public sealed class WasmDataTransactionException : WasmDataException
{
    public WasmDataTransactionException(string message, string? errorCode = null, bool isTransient = false)
        : base(message, errorCode, isTransient)
    {
    }

    public WasmDataTransactionException(string message, Exception innerException, string? errorCode = null, bool isTransient = false)
        : base(message, innerException, errorCode, isTransient)
    {
    }
}