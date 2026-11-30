namespace Glesity.Wasm.Data.Abstractions.Tests;

public sealed class ExceptionTests
{
    [Fact]
    public void Exception_Hierarchy_Is_Consistent()
    {
        Assert.IsAssignableFrom<Exception>(new WasmDataException());
        Assert.IsAssignableFrom<WasmDataException>(new WasmDataConnectionException());
        Assert.IsAssignableFrom<WasmDataException>(new WasmDataConstraintException());
        Assert.IsAssignableFrom<WasmDataConstraintException>(new WasmDataConflictException());
        Assert.IsAssignableFrom<WasmDataException>(new WasmDataTimeoutException());
        Assert.IsAssignableFrom<WasmDataException>(new WasmDataTransactionException());
    }

    [Fact]
    public void Exceptions_Preserve_ErrorCode_ProviderErrorCode_And_InnerException()
    {
        var inner = new InvalidOperationException("low-level failure");

        var constraint = new WasmDataConflictException(
            "Duplicate key",
            errorCode: 2067,
            innerException: inner,
            providerErrorCode: "SQLITE_CONSTRAINT_UNIQUE");

        Assert.Equal("Duplicate key", constraint.Message);
        Assert.Equal(2067, constraint.ErrorCode);
        Assert.Equal("SQLITE_CONSTRAINT_UNIQUE", constraint.ProviderErrorCode);
        Assert.Same(inner, constraint.InnerException);

        var txEx = new WasmDataTransactionException("Already committed", errorCode: 1, providerErrorCode: "25P01");
        Assert.Equal(1, txEx.ErrorCode);
        Assert.Equal("25P01", txEx.ProviderErrorCode);

        var timeoutEx = new WasmDataTimeoutException("Busy timeout", errorCode: 5, innerException: inner, providerErrorCode: "SQLITE_BUSY");
        Assert.Equal(5, timeoutEx.ErrorCode);
        Assert.Equal("SQLITE_BUSY", timeoutEx.ProviderErrorCode);
        Assert.Same(inner, timeoutEx.InnerException);
    }
}