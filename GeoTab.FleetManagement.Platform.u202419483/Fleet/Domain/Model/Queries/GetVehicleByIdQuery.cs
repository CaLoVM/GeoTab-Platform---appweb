namespace GeoTab.FleetManagement.Platform.u202419483.Fleet.Domain.Model.Queries;

/// <summary>Query that requests a single vehicle by its identifier.</summary>
/// <param name="VehicleId">The identifier of the vehicle to find.</param>
/// <remarks>Giancarlo Verastigue Martinez</remarks>
public record GetVehicleByIdQuery(int VehicleId);
