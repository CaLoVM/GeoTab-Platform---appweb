using GeoTab.FleetManagement.Platform.u202419483.Fleet.Application.QueryServices;
using GeoTab.FleetManagement.Platform.u202419483.Fleet.Domain.Model.Queries;
using GeoTab.FleetManagement.Platform.u202419483.Fleet.Domain.Model.ValueObjects;
using GeoTab.FleetManagement.Platform.u202419483.Fleet.Interfaces.Acl;

namespace GeoTab.FleetManagement.Platform.u202419483.Fleet.Application.Acl;

/// <summary>Default implementation of <see cref="IFleetContextFacade" />.</summary>
/// <param name="vehicleQueryService">The Fleet vehicle query service.</param>
/// <remarks>Giancarlo Verastigue Martinez</remarks>
public class FleetContextFacade(IVehicleQueryService vehicleQueryService) : IFleetContextFacade
{
    /// <inheritdoc />
    public async Task<bool> ExistsVehicleAsync(int vehicleId, CancellationToken cancellationToken)
    {
        var vehicle = await vehicleQueryService.Handle(new GetVehicleByIdQuery(vehicleId), cancellationToken);
        return vehicle is not null;
        
        
        
    }

    /// <inheritdoc />
    public async Task<bool> IsVehicleOperationalAsync(int vehicleId, CancellationToken cancellationToken)
    {
        var vehicle = await vehicleQueryService.Handle(new GetVehicleByIdQuery(vehicleId), cancellationToken);
        return vehicle is not null && vehicle.MaintenanceStatus == EMaintenanceStatus.Operational;
    }
}
