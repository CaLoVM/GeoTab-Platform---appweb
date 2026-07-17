using GeoTab.FleetManagement.Platform.u202419483.Fleet.Domain.Model.ValueObjects;
using GeoTab.FleetManagement.Platform.u202419483.Shared.Domain.Model.Entities;
using GeoTab.FleetManagement.Platform.u202419483.Shared.Domain.Model.ValueObjects;

namespace GeoTab.FleetManagement.Platform.u202419483.Fleet.Domain.Model.Aggregates;

/// <summary>
///     Aggregate root of the Fleet bounded context. Represents a single vehicle tracked by the
///     platform, its VIN, model, active period and the last telemetry report processed for it.
/// </summary>
/// <remarks>Giancarlo Verastigue Martinez</remarks>
public class Vehicle : IAuditableEntity
{
    /// <summary>Creates an empty vehicle with default values, required by EF Core materialization.</summary>
    public Vehicle()
    {
        VinNumber= string.Empty;
        Model = string.Empty;
        ActivePeriod = new Period();

    }

    /// <summary>Creates a new vehicle with the given identity and operating window.</summary>
    /// <param name="vinNumber">The vehicle identification number.</param>
    /// <param name="model">The commercial model name of the vehicle.</param>
    /// <param name="activePeriod">The period during which the vehicle is considered active/operational.</param>
    public Vehicle (string vinNumber,string model,Period activePeriod) : this()
    {
        VinNumber = vinNumber;
        Model = model;
        ActivePeriod = activePeriod;

    }

    /// <summary>
    ///     Gets the current maintenance status of the vehicle, computed as an invariant from
    ///     <see cref="ActivePeriod" /> rather than persisted: <see cref="EMaintenanceStatus.Operational" />
    ///     while the current UTC date falls within the active period, <see cref="EMaintenanceStatus.NeedsService" />
    ///     otherwise.
    /// </summary>
    public EMaintenanceStatus MaintenanceStatus
    {
        get
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var isWithinActivePeriod = today >= ActivePeriod.StartDate && today <= ActivePeriod.EndDate;
            return isWithinActivePeriod ? EMaintenanceStatus.Operational : EMaintenanceStatus.NeedsService;
        }
    }
    /// <summary>
    ///     Determines whether the vehicle is ready to be inspected, i.e. it has no telemetry
    ///     report currently awaiting review.
    /// </summary>
    /// <returns><c>false</c> while <see cref="LastReportId" /> holds a value (state InProgress); otherwise <c>true</c>.</returns>
    public bool IsReadyForInspection()
    {
        return LastReportId is null;
    }

    /// <summary>
    ///     Records that <paramref name="reportId" /> was processed for this vehicle. Idempotent:
    ///     re-applying the same report id has no effect.
    /// </summary>
    /// <param name="reportId">The identifier of the processed telemetry report.</param>
    public void RegisterProcessedReport(int reportId)
    {
        if (LastReportId == reportId) return;
        LastReportId = reportId;
    }
    
    /// <summary>The UTC timestamp at which the vehicle record was created.</summary>
    public DateTimeOffset? CreatedAt { get; set; }

    /// <summary>The UTC timestamp at which the vehicle record was last updated.</summary>
    public DateTimeOffset? UpdatedAt { get; set; }

    /// <summary>The surrogate primary key of the vehicle.</summary>
    public int Id { get;  }

    /// <summary>The vehicle identification number (VIN) that uniquely identifies the vehicle.</summary>
    public string VinNumber { get; private set; }

    /// <summary>The commercial model name of the vehicle.</summary>
    public string Model{get; set; }

    /// <summary>The period during which the vehicle is considered active/operational.</summary>
    public Period ActivePeriod { get; private set; }

    /// <summary>The identifier of the last telemetry report processed for this vehicle, or <c>null</c> if none has been processed.</summary>
    public int? LastReportId { get; private set; }
}