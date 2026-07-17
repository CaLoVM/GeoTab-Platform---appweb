using GeoTab.FleetManagement.Platform.u202419483.Fleet.Domain.Repositories;
using GeoTab.FleetManagement.Platform.u202419483.Shared.Application.Internal.EventHandlers;
using GeoTab.FleetManagement.Platform.u202419483.Shared.Domain.Repositories;
using GeoTab.FleetManagement.Platform.u202419483.Telemetry.Domain.Model.Events;

namespace GeoTab.FleetManagement.Platform.u202419483.Fleet.Application.Internal.EventHandlers;

/// <summary>
///     Reacts to <see cref="ReportProcessedEvent" /> on behalf of the Fleet bounded context, keeping
///     <c>Vehicle.LastReportId</c> in sync with the telemetry report most recently processed for it.
/// </summary>
/// <param name="vehicleRepository">The repository used to load and persist <see cref="Domain.Model.Aggregates.Vehicle" /> aggregates.</param>
/// <param name="unitOfWork">The unit of work used to commit the update atomically.</param>
/// <remarks>Giancarlo Verastigue Martinez</remarks>
public class ReportProcessedEventHandler(IVehicleRepository vehicleRepository, IUnitOfWork unitOfWork)
    : IEventHandler<ReportProcessedEvent>
{
    /// <summary>
    ///     Handles the event by updating the referenced vehicle's <c>LastReportId</c>. Idempotent: if the
    ///     vehicle already reflects this report as its last processed one, the handler is a no-op. Runs
    ///     inside a transaction, joining the caller's ambient transaction when one is already in progress.
    /// </summary>
    /// <param name="notification">The event describing the processed report.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    public async Task Handle(ReportProcessedEvent notification, CancellationToken cancellationToken)
    {
        await unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            var vehicle = await vehicleRepository.FindByIdAsync(notification.VehicleId, cancellationToken);
            if (vehicle is null || vehicle.LastReportId == notification.ReportId) return;

            vehicle.RegisterProcessedReport(notification.ReportId);
            await unitOfWork.CompleteAsync(cancellationToken);
        }, cancellationToken);
    }
}
