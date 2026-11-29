namespace Glesity.Wasm.Data.Abstractions;

public sealed class WasmDataConnectionException : WasmDataException
{
    public WasmDataConnectionException(string message, string? errorCode = null, bool isTransient = true)
        : base(message, errorCode, isTransient)
    {
    }

    public WasmDataConnectionException(string message, Exception innerException, string? errorCode = null, bool isTransient = true)
        : base(message, innerException, errorCode, isTransient)
    {
    }
}