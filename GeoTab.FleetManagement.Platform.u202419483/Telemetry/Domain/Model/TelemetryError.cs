namespace GeoTab.FleetManagement.Platform.u202419483.Telemetry.Domain.Model;

/// <summary>Enumerates the failure categories that can occur within the Telemetry bounded context.</summary>
/// <remarks>Giancarlo Verastigue Martinez</remarks>
public enum TelemetryError
{
    /// <summary>No error occurred.</summary>
    None,

    /// <summary>The operation was cancelled before completion.</summary>
    OperationCancelled,

    /// <summary>A database-level failure occurred while processing the operation.</summary>
    DatabaseError,

    /// <summary>An unexpected internal server failure occurred.</summary>
    InternalServerError,

    /// <summary>The vehicle referenced by the report could not be found.</summary>
    VehicleNotFound,

    /// <summary>The vehicle referenced by the report is currently under maintenance and cannot receive new reports.</summary>
    VehicleUnderMaintenance,

    /// <summary>The report's <c>ReportedAt</c> timestamp is later than the current date and time.</summary>
    InvalidReportedAt
}