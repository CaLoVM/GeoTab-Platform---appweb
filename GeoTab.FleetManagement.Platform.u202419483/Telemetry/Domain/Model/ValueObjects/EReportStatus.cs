namespace GeoTab.FleetManagement.Platform.u202419483.Telemetry.Domain.Model.ValueObjects;

/// <summary>Represents the processing status of a <see cref="Aggregates.TelemetryReport" />.</summary>
/// <remarks>Giancarlo Verastigue Martinez</remarks>
public enum EReportStatus
{
    /// <summary>
    ///     The report is in progress and not yet completed.
    /// </summary>
    InProgress = 0,

    /// <summary>
    ///     The report has been completed successfully.
    /// </summary>
    Completed = 1,

    /// <summary>
    ///     The report has failed to complete due to an error.
    /// </summary>
    Failed = 2
}