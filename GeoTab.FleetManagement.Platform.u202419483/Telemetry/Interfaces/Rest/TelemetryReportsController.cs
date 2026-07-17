using System.Net.Mime;
using GeoTab.FleetManagement.Platform.u202419483.Shared.Resources.Errors;
using GeoTab.FleetManagement.Platform.u202419483.Shared.Interfaces.Rest.ProblemDetails;
using GeoTab.FleetManagement.Platform.u202419483.Telemetry.Application.CommandServices;
using GeoTab.FleetManagement.Platform.u202419483.Telemetry.Interfaces.Rest.Resources;
using GeoTab.FleetManagement.Platform.u202419483.Telemetry.Interfaces.Rest.Transform;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Swashbuckle.AspNetCore.Annotations;

namespace GeoTab.FleetManagement.Platform.u202419483.Telemetry.Interfaces.Rest;

/// <summary>REST API controller exposing the Telemetry bounded context's telemetry report endpoints.</summary>
/// <param name="telemetryReportCommandService">The application service used to create telemetry reports.</param>
/// <param name="errorLocalizer">The localizer used to translate error messages.</param>
/// <param name="problemDetailsFactory">The factory used to build <c>ProblemDetails</c> responses.</param>
/// <remarks>Giancarlo Verastigue Martinez</remarks>
[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[SwaggerTag("Available TelemetryReport endpoints")]
public class TelemetryReportsController(
    ITelemetryReportCommandService telemetryReportCommandService,
    IStringLocalizer<ErrorMessages> errorLocalizer, // Renamed for clarity
    ProblemDetailsFactory problemDetailsFactory) // Inject ProblemDetailsFactory
    : ControllerBase
{
    private readonly IStringLocalizer<ErrorMessages> _errorLocalizer = errorLocalizer;
    private readonly ProblemDetailsFactory _problemDetailsFactory = problemDetailsFactory;

    /// <summary>Creates a new telemetry report for a vehicle.</summary>
    /// <param name="resource">The payload describing the report to create.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An HTTP 201 response with the created <see cref="TelemetryReportResource" /> on success; otherwise an HTTP 400 problem response.</returns>
    [HttpPost]
    [SwaggerOperation(
        Summary = "Create a telemetryReport",
        Description = "Create a telemetryReport",
        OperationId = "CreateTelemetryReport")]
    [SwaggerResponse(StatusCodes.Status201Created, "The telemetryReport was created", typeof(TelemetryReportResource))]
    [SwaggerResponse(StatusCodes.Status400BadRequest, "The telemetryReport was not created")]
    public async Task<IActionResult> CreateTelemetryReport([FromBody] CreateTelemetryReportResource resource,
        CancellationToken cancellationToken)
    {
        var createTelemetryReportCommand = CreateTelemetryReportCommandFromResourceAssembler.ToCommandFromResource(resource);
        var result = await telemetryReportCommandService.Handle(createTelemetryReportCommand, cancellationToken);

        return TelemetryActionResultAssembler.ToActionResultFromCreateTelemetryReportResult(
            this,
            result,
           _errorLocalizer,
            _problemDetailsFactory,
            createdTelemetryReport => StatusCode(StatusCodes.Status201Created,
                TelemetryReportResourceFromEntityAssembler.ToResourceFromEntity(createdTelemetryReport))
        );
    }
}
