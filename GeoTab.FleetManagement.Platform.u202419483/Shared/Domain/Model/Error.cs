namespace GeoTab.FleetManagement.Platform.u202419483.Shared.Domain.Model;

/// <summary>
///     Represents a domain error.
/// </summary>
/// <param name="Code">The unique error code.</param>
/// <param name="Message">The error message.</param>
/// <remarks>Giancarlo Verastigue Martinez</remarks>
public record Error(string Code, string Message)
{
    /// <summary>Represents the absence of an error.</summary>
    public static readonly Error None = new(string.Empty, string.Empty);

    /// <summary>Indicates that a result value that was expected to be non-null was null.</summary>
    public static readonly Error NullValue = new("Error.NullValue", "The specified result value is null.");
}