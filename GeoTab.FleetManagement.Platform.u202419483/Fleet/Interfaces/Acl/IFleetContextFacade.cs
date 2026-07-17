namespace GeoTab.FleetManagement.Platform.u202419483.Fleet.Interfaces.Acl;

/// <summary>
///     Anti-Corruption Layer exposing read-only Fleet facts to other bounded contexts, without
///     letting them depend on the <c>Vehicle</c> aggregate or the Fleet domain repository directly.
/// </summary>
/// <remarks>Giancarlo Verastigue Martinez</remarks>
public interface IFleetContextFacade
{
    /// <summary>Determines whether a vehicle with the given identifier exists.</summary>
    /// <param name="vehicleId">The identifier of the vehicle.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><c>true</c> when the vehicle exists.</returns>
    Task<bool> ExistsVehicleAsync(int vehicleId, CancellationToken cancellationToken);

    /// <summary>Determines whether a vehicle is currently operational (not under maintenance).</summary>
    /// <param name="vehicleId">The identifier of the vehicle.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><c>true</c> when the vehicle exists and its maintenance status is Operational.</returns>
    Task<bool> IsVehicleOperationalAsync(int vehicleId, CancellationToken cancellationToken);
}
