using GeoTab.FleetManagement.Platform.u202419483.Fleet.Domain.Model.ValueObjects;
using GeoTab.FleetManagement.Platform.u202419483.Shared.Domain.Model.ValueObjects;

namespace GeoTab.FleetManagement.Platform.u202419483.Fleet.Interfaces.Rest.Resources;

/// <summary>REST representation of a vehicle's active period.</summary>
/// <param name="StartDate">The date on which the active period starts.</param>
/// <param name="EndDate">The date on which the active period ends.</param>
/// <remarks>Giancarlo Verastigue Martinez</remarks>
public record ActivePeriodResource(DateOnly StartDate, DateOnly EndDate);

/// <summary>REST representation of a vehicle, returned by the Fleet API.</summary>
/// <param name="Id">The identifier of the vehicle.</param>
/// <param name="VinNumber">The vehicle identification number.</param>
/// <param name="Model">The commercial model name of the vehicle.</param>
/// <param name="ActivePeriod">The period during which the vehicle is considered active/operational.</param>
/// <param name="LastReportId">The identifier of the last telemetry report processed for the vehicle, if any.</param>
/// <param name="MaintenanceStatus">The current maintenance status of the vehicle.</param>
/// <param name="IsReadyForInspection">Whether the vehicle has no telemetry report currently awaiting review.</param>
/// <remarks>Giancarlo Verastigue Martinez</remarks>
public record VehicleResource( int Id,
    string VinNumber,
    string Model,
    ActivePeriodResource ActivePeriod,
    int? LastReportId,
    EMaintenanceStatus MaintenanceStatus,
    bool IsReadyForInspection);