using GeoTab.FleetManagement.Platform.u202419483.Shared.Resources.Errors;
using GeoTab.FleetManagement.Platform.u202419483.Shared.Application.Model;
using GeoTab.FleetManagement.Platform.u202419483.Shared.Interfaces.Rest.ProblemDetails;
using GeoTab.FleetManagement.Platform.u202419483.Telemetry.Domain.Model;
using GeoTab.FleetManagement.Platform.u202419483.Telemetry.Domain.Model.Aggregates;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace GeoTab.FleetManagement.Platform.u202419483.Telemetry.Interfaces.Rest.Transform;

/// <summary>Translates Telemetry application-layer results into ASP.NET Core <see cref="IActionResult" /> responses.</summary>
/// <remarks>Giancarlo Verastigue Martinez</remarks>
public static class TelemetryActionResultAssembler
{
    /// <summary>Maps a <see cref="TelemetryError" /> to the corresponding HTTP status code.</summary>
    /// <param name="error">The domain error to map.</param>
    /// <returns>The HTTP status code that best represents the given error.</returns>
    private static int ToStatusCodeFromTelemetryError(TelemetryError error)
    {
        return error switch
        {
            TelemetryError.OperationCancelled => StatusCodes.Status409Conflict,
            TelemetryError.DatabaseError => StatusCodes.Status500InternalServerError,
            TelemetryError.InternalServerError => StatusCodes.Status500InternalServerError,
            _ => StatusCodes.Status400BadRequest // Default
        };
    }

    /// <summary>Converts the <see cref="Result{T}" /> of a create-telemetry-report operation into an <see cref="IActionResult" />.</summary>
    /// <param name="controller">The controller invoking this assembler, used to build the response.</param>
    /// <param name="result">The result returned by the command service.</param>
    /// <param name="errorLocalizer">The localizer used to translate error messages.</param>
    /// <param name="problemDetailsFactory">The factory used to build <c>ProblemDetails</c> responses on failure.</param>
    /// <param name="successAction">Callback invoked with the created report to build the success response.</param>
    /// <returns>The action result produced by <paramref name="successAction" /> on success, or a problem details response on failure.</returns>
    public static IActionResult ToActionResultFromCreateTelemetryReportResult(
        ControllerBase controller,
        Result<TelemetryReport> result,
        IStringLocalizer<ErrorMessages> errorLocalizer,
        ProblemDetailsFactory problemDetailsFactory,
        Func<TelemetryReport, IActionResult> successAction)
    {
        if (result.IsSuccess) return successAction(result.Value!);

        var statusCode = ToStatusCodeFromTelemetryError((TelemetryError)result.Error!);
        return problemDetailsFactory.CreateProblemDetails(controller, statusCode, result.Error, result.Message);
    }
}
