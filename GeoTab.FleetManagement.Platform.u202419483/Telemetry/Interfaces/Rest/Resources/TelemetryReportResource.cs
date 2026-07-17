namespace GeoTab.FleetManagement.Platform.u202419483.Telemetry.Interfaces.Rest.Resources;

/// <summary>REST representation of a telemetry report, returned by the Telemetry API.</summary>
/// <param name="Id">The identifier of the report.</param>
/// <param name="VehicleId">The identifier of the vehicle the report belongs to.</param>
/// <param name="FuelLevel">The fuel level captured by the report.</param>
/// <param name="ReportStatus">The display name of the report's processing status.</param>
/// <param name="ReportedAt">The date and time at which the report was generated.</param>
/// <remarks>Giancarlo Verastigue Martinez</remarks>
public record TelemetryReportResource(
    int Id,
    int VehicleId,
    string FuelLevel,
    string ReportStatus,
    DateTimeOffset ReportedAt);