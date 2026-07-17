using GeoTab.FleetManagement.Platform.u202419483.Fleet.Domain.Model.Aggregates;
using GeoTab.FleetManagement.Platform.u202419483.Fleet.Interfaces.Rest.Resources;

namespace GeoTab.FleetManagement.Platform.u202419483.Fleet.Interfaces.Rest.Transform;

/// <summary>Assembles a <see cref="VehicleResource" /> from a <see cref="Vehicle" /> aggregate.</summary>
/// <remarks>Giancarlo Verastigue Martinez</remarks>
public static class VehicleResourceFromEntityAssembler
{
    /// <summary>Converts a <see cref="Vehicle" /> aggregate into its REST <see cref="VehicleResource" /> representation.</summary>
    /// <param name="entity">The vehicle aggregate to convert.</param>
    /// <returns>The equivalent <see cref="VehicleResource" />.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="entity" /> is <c>null</c>.</exception>
    public static VehicleResource ToResourceFromEntity(Vehicle entity)
    {
        if (entity == null)
            throw new ArgumentNullException(nameof(entity),
                "Vehicle entity cannot be null when converting to resource.");
        return new VehicleResource(
            entity.Id,
            entity.VinNumber,
            entity.Model,
            new ActivePeriodResource(entity.ActivePeriod.StartDate, entity.ActivePeriod.EndDate),
            entity.LastReportId,
            entity.MaintenanceStatus,
            entity.IsReadyForInspection());
    }
}