using GeoTab.FleetManagement.Platform.u202419483.Shared.Application.Model;
using GeoTab.FleetManagement.Platform.u202419483.Telemetry.Domain.Model.Aggregates;
using GeoTab.FleetManagement.Platform.u202419483.Telemetry.Domain.Model.Commands;

namespace GeoTab.FleetManagement.Platform.u202419483.Telemetry.Application.CommandServices;

/// <summary>Application service that handles commands that mutate <see cref="TelemetryReport" /> aggregates.</summary>
/// <remarks>Giancarlo Verastigue Martinez</remarks>
public interface ITelemetryReportCommandService
{
    /// <summary>Handles a <see cref="CreateTelemetryReportCommand" />, validating and persisting a new telemetry report.</summary>
    /// <param name="command">The command carrying the data of the report to create.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A <see cref="Result{T}" /> wrapping the created <see cref="TelemetryReport" /> on success, or an error on failure.</returns>
    Task<Result<TelemetryReport>> Handle(CreateTelemetryReportCommand command, CancellationToken cancellationToken);
}