using GeoTab.FleetManagement.Platform.u202419483.Shared.Resources.Errors;
using GeoTab.FleetManagement.Platform.u202419483.Shared.Resources;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
// For base ProblemDetailsFactory
// For ErrorMessages
// For Shared.Commons

// For StatusCodes

namespace GeoTab.FleetManagement.Platform.u202419483.Shared.Interfaces.Rest.ProblemDetails;

/// <summary>
///     Builds localized RFC 7807 <c>ProblemDetails</c> responses from either a bounded-context error
///     enum or a raw title/detail localization key pair.
/// </summary>
/// <remarks>Giancarlo Verastigue Martinez</remarks>
public class ProblemDetailsFactory
{
    private readonly Microsoft.AspNetCore.Mvc.Infrastructure.ProblemDetailsFactory
        _aspNetCoreProblemDetailsFactory; // Corrected type and name

    private readonly IStringLocalizer<CommonMessages> _commonLocalizer; // Corrected to Commons
    private readonly IStringLocalizer<ErrorMessages> _errorLocalizer;

    /// <summary>Creates a new <see cref="ProblemDetailsFactory" />.</summary>
    /// <param name="errorLocalizer">The localizer used to translate bounded-context error messages.</param>
    /// <param name="commonLocalizer">The localizer used to translate common/generic messages.</param>
    /// <param name="aspNetCoreProblemDetailsFactory">The underlying ASP.NET Core factory used to build the base <c>ProblemDetails</c> instance.</param>
    public ProblemDetailsFactory(
        IStringLocalizer<ErrorMessages> errorLocalizer,
        IStringLocalizer<CommonMessages> commonLocalizer, // Corrected to Commons
        Microsoft.AspNetCore.Mvc.Infrastructure.ProblemDetailsFactory
            aspNetCoreProblemDetailsFactory) // Corrected injected type
    {
        _errorLocalizer = errorLocalizer;
        _commonLocalizer = commonLocalizer;
        _aspNetCoreProblemDetailsFactory = aspNetCoreProblemDetailsFactory; // Corrected assignment
    }

    /// <summary>Builds a <c>ProblemDetails</c> action result for a bounded-context error enum value.</summary>
    /// <param name="controller">The controller building the response.</param>
    /// <param name="statusCode">The HTTP status code to return.</param>
    /// <param name="errorEnum">The specific error enum value (e.g. <c>FleetError</c>, <c>TelemetryError</c>), or <c>null</c> for a generic error.</param>
    /// <param name="detailMessage">The localized message describing the failure.</param>
    /// <returns>An <see cref="IActionResult" /> carrying the <c>ProblemDetails</c> response.</returns>
    public IActionResult CreateProblemDetails(
        ControllerBase controller,
        int statusCode,
        Enum? errorEnum, // The specific error enum (IamError, ProfilesError, etc.)
        string detailMessage) // The localized message from the application service
    {
        // Leverage the base ProblemDetailsFactory for initial creation
        var problemDetails = _aspNetCoreProblemDetailsFactory.CreateProblemDetails( // Corrected usage
            controller.HttpContext,
            statusCode,
            errorEnum != null ? _errorLocalizer[$"{errorEnum}"] : _commonLocalizer["GenericError"],
            detail: detailMessage
        );

        // Ensure problemDetails is not null (shouldn't be with default factory)
        if (problemDetails == null)
        {
            problemDetails = new Microsoft.AspNetCore.Mvc.ProblemDetails
            {
                Status = statusCode,
                Title = errorEnum != null ? _errorLocalizer[$"{errorEnum}"] : _commonLocalizer["GenericError"],
                Detail = detailMessage,
                Instance = controller.HttpContext.Request.Path
            };
        }
        else
        {
            problemDetails.Title =
                errorEnum != null ? _errorLocalizer[$"{errorEnum}"] : _commonLocalizer["GenericError"];
            problemDetails.Detail = detailMessage;
            problemDetails.Instance = controller.HttpContext.Request.Path;
        }

        return controller.StatusCode(statusCode, problemDetails);
    }

    // Overload for when there's no specific error enum, just a generic message
    /// <summary>Builds a <c>ProblemDetails</c> action result from raw localization keys, without a bounded-context error enum.</summary>
    /// <param name="controller">The controller building the response.</param>
    /// <param name="statusCode">The HTTP status code to return.</param>
    /// <param name="titleKey">The localization key for the problem's title.</param>
    /// <param name="detailKey">The localization key for the problem's detail message.</param>
    /// <param name="detailArgs">Optional formatting arguments for the localized detail message.</param>
    /// <returns>An <see cref="IActionResult" /> carrying the <c>ProblemDetails</c> response.</returns>
    public IActionResult CreateProblemDetails(
        ControllerBase controller,
        int statusCode,
        string titleKey, // Key for localized title
        string detailKey, // Key for localized detail
        params object[] detailArgs)
    {
        var problemDetails = _aspNetCoreProblemDetailsFactory.CreateProblemDetails( // Corrected usage
            controller.HttpContext,
            statusCode,
            _commonLocalizer[titleKey],
            detail: _errorLocalizer[detailKey, detailArgs],
            instance: controller.HttpContext.Request.Path
        );
        return controller.StatusCode(statusCode, problemDetails);
    }
}