namespace GeoTab.FleetManagement.Platform.u202419483.Fleet.Domain.Model.ValueObjects;

/// <summary>
///     Represents the operational status of a <see cref="Aggregates.Vehicle" />, computed from
///     its <c>ActivePeriod</c> rather than persisted.
/// </summary>
/// <remarks>Giancarlo Verastigue Martinez</remarks>
public enum EMaintenanceStatus
{
    /// <summary>The current date falls within the vehicle's active period.</summary>
    Operational,

    /// <summary>The current date falls outside the vehicle's active period.</summary>
    NeedsService
}
