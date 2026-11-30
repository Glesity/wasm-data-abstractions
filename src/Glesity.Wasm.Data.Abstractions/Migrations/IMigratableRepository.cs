namespace Glesity.Wasm.Data.Abstractions;

/// <summary>
/// Represents a repository capable of synchronizing its underlying database schema with the current entity model.
/// </summary>
public interface IMigratableRepository
{
    /// <summary>Synchronously creates and synchronizes the table and indexes, then runs optional one-time <paramref name="customSteps"/>.</summary>
    void Migrate(Action<IMigrationStep>? customSteps = null);

    /// <summary>Asynchronously creates and synchronizes the table and indexes, then runs optional one-time <paramref name="customSteps"/>.</summary>
    ValueTask MigrateAsync(Action<IMigrationStep>? customSteps = null, CancellationToken cancellationToken = default)
#if NETSTANDARD2_0
        ;
#else
    {
        cancellationToken.ThrowIfCancellationRequested();
        Migrate(customSteps);
        return default;
    }
#endif
}