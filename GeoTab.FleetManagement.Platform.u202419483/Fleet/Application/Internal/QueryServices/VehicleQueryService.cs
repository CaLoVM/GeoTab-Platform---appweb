using GeoTab.FleetManagement.Platform.u202419483.Fleet.Application.QueryServices;
using GeoTab.FleetManagement.Platform.u202419483.Fleet.Domain.Model.Aggregates;
using GeoTab.FleetManagement.Platform.u202419483.Fleet.Domain.Model.Queries;
using GeoTab.FleetManagement.Platform.u202419483.Fleet.Domain.Repositories;

namespace GeoTab.FleetManagement.Platform.u202419483.Fleet.Application.Internal.QueryServices;

/// <summary>Default implementation of <see cref="IVehicleQueryService" />, reading vehicles through <see cref="IVehicleRepository" />.</summary>
/// <param name="vehicleRepository">The repository used to read <see cref="Vehicle" /> aggregates.</param>
/// <remarks>Giancarlo Verastigue Martinez</remarks>
public class VehicleQueryService(IVehicleRepository vehicleRepository) : IVehicleQueryService
{
    /// <inheritdoc />
    public async Task<IEnumerable<Vehicle>> Handle(GetAllVehiclesQuery query, CancellationToken cancellationToken)
    {
        return await vehicleRepository.ListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<Vehicle?> Handle(GetVehicleByIdQuery query, CancellationToken cancellationToken)
    {
        return await vehicleRepository.FindByIdAsync(query.VehicleId, cancellationToken);
    }
}