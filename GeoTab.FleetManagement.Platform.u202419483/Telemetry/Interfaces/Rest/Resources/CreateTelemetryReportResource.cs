using GeoTab.FleetManagement.Platform.u202419483.Telemetry.Domain.Model.ValueObjects;

namespace GeoTab.FleetManagement.Platform.u202419483.Telemetry.Interfaces.Rest.Resources;

/// <summary>REST payload received when a client requests the creation of a new telemetry report.</summary>
/// <param name="VehicleId">The identifier of the vehicle the report belongs to.</param>
/// <param name="FuelLevel">The fuel level captured by the report.</param>
/// <param name="ReportStatus">The processing status of the report.</param>
/// <param name="ReportedAt">The date and time at which the report was generated.</param>
/// <remarks>Giancarlo Verastigue Martinez</remarks>
public record CreateTelemetryReportResource(
    int VehicleId,
    string FuelLevel,
    EReportStatus ReportStatus,
    DateTimeOffset ReportedAt
    );