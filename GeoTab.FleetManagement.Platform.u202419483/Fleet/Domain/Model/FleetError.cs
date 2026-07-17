namespace GeoTab.FleetManagement.Platform.u202419483.Fleet.Domain.Model;

/// <summary>Enumerates the failure categories that can occur within the Fleet bounded context.</summary>
/// <remarks>Giancarlo Verastigue Martinez</remarks>
public enum FleetError
{
    /// <summary>No error occurred.</summary>
    None,

    /// <summary>The operation was cancelled before completion.</summary>
    OperationCancelled,

    /// <summary>The requested vehicle could not be found.</summary>
    VehicleNotFound,

    /// <summary>A database-level failure occurred while processing the operation.</summary>
    DatabaseError,

    /// <summary>An unexpected internal server failure occurred.</summary>
    InternalServerError,
}