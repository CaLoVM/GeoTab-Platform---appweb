using GeoTab.FleetManagement.Platform.u202419483.Telemetry.Domain.Model.Commands;
using GeoTab.FleetManagement.Platform.u202419483.Telemetry.Interfaces.Rest.Resources;

namespace GeoTab.FleetManagement.Platform.u202419483.Telemetry.Interfaces.Rest.Transform;

/// <summary>Assembles a <see cref="CreateTelemetryReportCommand" /> from an incoming <see cref="CreateTelemetryReportResource" />.</summary>
/// <remarks>Giancarlo Verastigue Martinez</remarks>
public static class CreateTelemetryReportCommandFromResourceAssembler
{
    /// <summary>Converts a <see cref="CreateTelemetryReportResource" /> into a <see cref="CreateTelemetryReportCommand" />.</summary>
    /// <param name="resource">The REST resource received from the client.</param>
    /// <returns>The equivalent <see cref="CreateTelemetryReportCommand" />.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="resource" /> is <c>null</c>.</exception>
    public static CreateTelemetryReportCommand ToCommandFromResource(CreateTelemetryReportResource resource)
    {
        if (resource == null)
            throw new ArgumentNullException(nameof(resource),
                "CreateTelemetryReportResource cannot be null when converting to command.");
        return new CreateTelemetryReportCommand(resource.VehicleId, resource.FuelLevel, resource.ReportStatus, resource.ReportedAt);
    }
}