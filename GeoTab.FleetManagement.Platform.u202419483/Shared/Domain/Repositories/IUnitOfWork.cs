namespace GeoTab.FleetManagement.Platform.u202419483.Shared.Domain.Repositories;

/// <summary>
///     Unit of work interface for all repositories
/// </summary>
/// <remarks>Giancarlo Verastigue Martinez</remarks>
public interface IUnitOfWork
{
    /// <summary>
    ///     Save changes to the repository
    /// </summary>
    /// <param name="cancellationToken">The cancellation token</param>
    /// <returns></returns>
    Task CompleteAsync(CancellationToken cancellationToken = default);

    /// <summary>
    ///     Runs <paramref name="operation" /> atomically. When no transaction is already in progress on the
    ///     underlying context, a new one is started, committed on success and rolled back on failure; when a
    ///     transaction is already in progress (e.g. an outer call further up the stack), <paramref name="operation" />
    ///     simply joins it.
    /// </summary>
    /// <param name="operation">The operation to run atomically.</param>
    /// <param name="cancellationToken">The cancellation token</param>
    Task ExecuteInTransactionAsync(Func<Task> operation, CancellationToken cancellationToken = default);
}