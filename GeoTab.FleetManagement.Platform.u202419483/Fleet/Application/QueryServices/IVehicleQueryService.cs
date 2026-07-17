using GeoTab.FleetManagement.Platform.u202419483.Fleet.Domain.Model.Aggregates;
using GeoTab.FleetManagement.Platform.u202419483.Fleet.Domain.Model.Queries;

namespace GeoTab.FleetManagement.Platform.u202419483.Fleet.Application.QueryServices;

/// <summary>Application service that handles queries over <see cref="Vehicle" /> aggregates.</summary>
/// <remarks>Giancarlo Verastigue Martinez</remarks>
public interface IVehicleQueryService
{
    //Task<Vehicle?> Handle(GetVehicleByIdQuery query, CancellationToken cancellationToken);

    /// <summary>Handles a <see cref="GetAllVehiclesQuery" />.</summary>
    /// <param name="query">The query requesting the full list of vehicles.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The collection of all registered vehicles.</returns>
    Task<IEnumerable<Vehicle>> Handle(GetAllVehiclesQuery query, CancellationToken cancellationToken);

    /// <summary>Handles a <see cref="GetVehicleByIdQuery" />.</summary>
    /// <param name="query">The query carrying the identifier of the vehicle to find.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The matching <see cref="Vehicle" />, or <c>null</c> if it does not exist.</returns>
    Task<Vehicle?> Handle(GetVehicleByIdQuery query, CancellationToken cancellationToken);
}