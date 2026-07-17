
using Cortex.Mediator;
using GeoTab.FleetManagement.Platform.u202419483.Fleet.Interfaces.Acl;
using GeoTab.FleetManagement.Platform.u202419483.Shared.Resources.Errors;
using GeoTab.FleetManagement.Platform.u202419483.Shared.Application.Model;
using GeoTab.FleetManagement.Platform.u202419483.Shared.Domain.Repositories;
using GeoTab.FleetManagement.Platform.u202419483.Telemetry.Application.CommandServices;
using GeoTab.FleetManagement.Platform.u202419483.Telemetry.Domain.Model;
using GeoTab.FleetManagement.Platform.u202419483.Telemetry.Domain.Model.Aggregates;
using GeoTab.FleetManagement.Platform.u202419483.Telemetry.Domain.Model.Commands;
using GeoTab.FleetManagement.Platform.u202419483.Telemetry.Domain.Model.Events;
using GeoTab.FleetManagement.Platform.u202419483.Telemetry.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace GeoTab.FleetManagement.Platform.u202419483.Telemetry.Application.Internal.CommandServices;

/// <summary>
///     Default implementation of <see cref="ITelemetryReportCommandService" />. Validates that the report
///     timestamp is not in the future and that the referenced vehicle exists and is operational (via
///     <see cref="IFleetContextFacade" />) before persisting the report.
/// </summary>
/// <param name="telemetryReportRepository">The repository used to persist <see cref="TelemetryReport" /> aggregates.</param>
/// <param name="fleetContextFacade">The Fleet anti-corruption layer used to validate the referenced vehicle.</param>
/// <param name="unitOfWork">The unit of work used to commit pending changes.</param>
/// <param name="mediator">The mediator used to publish <see cref="ReportProcessedEvent" /> once the report is persisted.</param>
/// <param name="localizer">The localizer used to translate <see cref="TelemetryError" /> values into user-facing messages.</param>
/// <remarks>Giancarlo Verastigue Martinez</remarks>
public class TelemetryReportCommandService(
    ITelemetryReportRepository telemetryReportRepository,
    IFleetContextFacade fleetContextFacade,
    IUnitOfWork unitOfWork,
    IMediator mediator,
    IStringLocalizer<ErrorMessages> localizer) // Inject IStringLocalizer
    : ITelemetryReportCommandService
{
    private readonly IStringLocalizer<ErrorMessages> _localizer = localizer;

    /// <inheritdoc />
    public async Task<Result<TelemetryReport>> Handle(CreateTelemetryReportCommand command, CancellationToken cancellationToken)
    {

        if (command.ReportedAt > DateTime.UtcNow)
            return Result<TelemetryReport>.Failure(
                TelemetryError.InvalidReportedAt,
                _localizer[nameof(TelemetryError.InvalidReportedAt)]);

        if (!await fleetContextFacade.ExistsVehicleAsync(command.VehicleId, cancellationToken))
            return Result<TelemetryReport>.Failure(TelemetryError.VehicleNotFound,
                _localizer[nameof(TelemetryError.VehicleNotFound)]);

        if (!await fleetContextFacade.IsVehicleOperationalAsync(command.VehicleId, cancellationToken))
            return Result<TelemetryReport>.Failure(TelemetryError.VehicleUnderMaintenance,
                _localizer[nameof(TelemetryError.VehicleUnderMaintenance)]);



        var telemetryReport = new TelemetryReport(command);
        try
        {
            await unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                await telemetryReportRepository.AddAsync(telemetryReport, cancellationToken);
                await unitOfWork.CompleteAsync(cancellationToken);

                await mediator.PublishAsync(
                    new ReportProcessedEvent(telemetryReport.VehicleId, telemetryReport.Id, telemetryReport.ReportedAt),
                    cancellationToken);
            }, cancellationToken);

            return Result<TelemetryReport>.Success(telemetryReport);
        }
        catch (OperationCanceledException)
        {
            return Result<TelemetryReport>.Failure(TelemetryError.OperationCancelled,
                _localizer[nameof(TelemetryError.OperationCancelled)]);
        }
        catch (DbUpdateException)
        {
            // Log the exception details here if an ILogger is injected
            return Result<TelemetryReport>.Failure(TelemetryError.DatabaseError,
                _localizer[nameof(TelemetryError.DatabaseError)]);
        }
        catch (Exception)
        {
            // Log the exception details here if an ILogger is injected
            return Result<TelemetryReport>.Failure(TelemetryError.InternalServerError,
                _localizer[nameof(TelemetryError.InternalServerError)]);
        }
    }
    
}