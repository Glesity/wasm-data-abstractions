namespace Glesity.Wasm.Data.Abstractions.Tests;

public sealed class ExceptionTests
{
    [Fact]
    public void WasmDataException_StoresErrorCodeAndTransientFlag()
    {
        var ex = new WasmDataException("Database is locked", errorCode: "SQLITE_BUSY", isTransient: true);

        Assert.Equal("Database is locked", ex.Message);
        Assert.Equal("SQLITE_BUSY", ex.ErrorCode);
        Assert.True(ex.IsTransient);
    }

    [Fact]
    public void WasmDataConnectionException_DefaultsToTransient()
    {
        var inner = new TimeoutException("Socket timed out");
        var ex = new WasmDataConnectionException("Failed to connect to Postgres", inner, errorCode: "08006");

        Assert.IsType<WasmDataException>(ex, exactMatch: false);
        Assert.Same(inner, ex.InnerException);
        Assert.Equal("08006", ex.ErrorCode);
        Assert.True(ex.IsTransient);
    }

    [Fact]
    public void WasmDataConstraintException_IsNeverTransientAndCapturesConstraintName()
    {
        var ex = new WasmDataConstraintException(
            "Duplicate key value violates unique constraint",
            constraintName: "idx_username",
            errorCode: "23505");

        Assert.IsAssignableFrom<WasmDataException>(ex);
        Assert.Equal("idx_username", ex.ConstraintName);
        Assert.Equal("23505", ex.ErrorCode);
        Assert.False(ex.IsTransient);
    }

    [Fact]
    public void WasmDataTransactionException_InheritsFromWasmDataException()
    {
        var ex = new WasmDataTransactionException("Transaction already committed", errorCode: "25000");

        Assert.IsType<WasmDataException>(ex, exactMatch: false);
        Assert.Equal("25000", ex.ErrorCode);
        Assert.False(ex.IsTransient);
    }
}