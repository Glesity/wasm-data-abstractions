namespace Glesity.Wasm.Data.Abstractions;

public interface IDataTransaction : IDisposable
{
    void Commit();
    void Rollback();
}