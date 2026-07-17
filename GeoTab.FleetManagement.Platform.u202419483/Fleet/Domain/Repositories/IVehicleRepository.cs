using GeoTab.FleetManagement.Platform.u202419483.Fleet.Domain.Model.Aggregates;
using GeoTab.FleetManagement.Platform.u202419483.Shared.Domain.Repositories;

namespace GeoTab.FleetManagement.Platform.u202419483.Fleet.Domain.Repositories;

/// <summary>Repository abstraction for persisting and retrieving <see cref="Vehicle" /> aggregates.</summary>
/// <remarks>Giancarlo Verastigue Martinez</remarks>
public interface IVehicleRepository : IBaseRepository<Vehicle>
{

}