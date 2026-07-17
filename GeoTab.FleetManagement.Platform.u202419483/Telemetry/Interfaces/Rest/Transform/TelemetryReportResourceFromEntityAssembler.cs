using GeoTab.FleetManagement.Platform.u202419483.Telemetry.Domain.Model.Aggregates;
using GeoTab.FleetManagement.Platform.u202419483.Telemetry.Interfaces.Rest.Resources;
using Microsoft.OpenApi;

namespace GeoTab.FleetManagement.Platform.u202419483.Telemetry.Interfaces.Rest.Transform;

/// <summary>Assembles a <see cref="TelemetryReportResource" /> from a <see cref="TelemetryReport" /> aggregate.</summary>
/// <remarks>Giancarlo Verastigue Martinez</remarks>
public static class TelemetryReportResourceFromEntityAssembler
{
    /// <summary>Converts a <see cref="TelemetryReport" /> aggregate into its REST <see cref="TelemetryReportResource" /> representation.</summary>
    /// <param name="entity">The telemetry report aggregate to convert.</param>
    /// <returns>The equivalent <see cref="TelemetryReportResource" />.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="entity" /> is <c>null</c>.</exception>
    public static TelemetryReportResource ToResourceFromEntity(TelemetryReport entity)
    {
        if (entity == null)
            throw new ArgumentNullException(nameof(entity),
                "TelemetryReport entity cannot be null when converting to resource.");
        

        return new TelemetryReportResource(
            entity.Id,
            entity.VehicleId,
            entity.FuelLevel,
            entity.ReportStatus.GetDisplayName(),
            entity.ReportedAt);
    } 
}