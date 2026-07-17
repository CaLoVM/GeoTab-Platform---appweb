using GeoTab.FleetManagement.Platform.u202419483.Shared.Domain.Model.Events;

namespace GeoTab.FleetManagement.Platform.u202419483.Telemetry.Domain.Model.Events;

/// <summary>Raised once a telemetry report has been successfully persisted for a vehicle.</summary>
/// <param name="VehicleId">The identifier of the vehicle the report belongs to.</param>
/// <param name="ReportId">The identifier of the processed report.</param>
/// <param name="ReportedAt">The date and time at which the report was generated.</param>
/// <remarks>Giancarlo Verastigue Martinez</remarks>
public record ReportProcessedEvent(int VehicleId, int ReportId, DateTimeOffset ReportedAt) : IEvent;
