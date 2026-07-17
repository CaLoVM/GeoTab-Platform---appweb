using GeoTab.FleetManagement.Platform.u202419483.Shared.Domain.Repositories;
using GeoTab.FleetManagement.Platform.u202419483.Telemetry.Domain.Model.Aggregates;

namespace GeoTab.FleetManagement.Platform.u202419483.Telemetry.Domain.Repositories;

/// <summary>Repository abstraction for persisting and retrieving <see cref="TelemetryReport" /> aggregates.</summary>
/// <remarks>Giancarlo Verastigue Martinez</remarks>
public interface ITelemetryReportRepository : IBaseRepository<TelemetryReport>
{

}