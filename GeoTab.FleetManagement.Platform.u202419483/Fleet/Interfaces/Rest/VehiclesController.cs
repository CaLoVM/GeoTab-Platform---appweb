using System.Net.Mime;
using GeoTab.FleetManagement.Platform.u202419483.Fleet.Application.QueryServices;
using GeoTab.FleetManagement.Platform.u202419483.Fleet.Domain.Model.Queries;
using GeoTab.FleetManagement.Platform.u202419483.Fleet.Interfaces.Rest.Resources;
using GeoTab.FleetManagement.Platform.u202419483.Fleet.Interfaces.Rest.Transform;
using GeoTab.FleetManagement.Platform.u202419483.Shared.Resources.Errors;
using GeoTab.FleetManagement.Platform.u202419483.Shared.Interfaces.Rest.ProblemDetails;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Swashbuckle.AspNetCore.Annotations;

namespace GeoTab.FleetManagement.Platform.u202419483.Fleet.Interfaces.Rest;

/// <summary>REST API controller exposing the Fleet bounded context's vehicle endpoints.</summary>
/// <param name="vehicleQueryService">The application service used to query vehicles.</param>
/// <param name="errorLocalizer">The localizer used to translate error messages.</param>
/// <param name="problemDetailsFactory">The factory used to build <c>ProblemDetails</c> responses.</param>
/// <remarks>Giancarlo Verastigue Martinez</remarks>
[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[SwaggerTag("Available Vehicle endpoints")]
public class VehiclesController(
    IVehicleQueryService vehicleQueryService,
    IStringLocalizer<ErrorMessages> errorLocalizer, // Renamed for clarity
    ProblemDetailsFactory problemDetailsFactory) // Inject ProblemDetailsFactory
    : ControllerBase
{
    private readonly IStringLocalizer<ErrorMessages> _errorLocalizer = errorLocalizer;
    private readonly ProblemDetailsFactory _problemDetailsFactory = problemDetailsFactory;

    /// <summary>Gets all vehicles registered in the platform.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An HTTP 200 response with the list of <see cref="VehicleResource" />.</returns>
    [HttpGet]
    [SwaggerOperation(
        Summary = "Get all vehicles",
        Description = "Get all vehicles",
        OperationId = "GetAllVehicles")]
    [SwaggerResponse(StatusCodes.Status200OK, "The vehicles were found", typeof(IEnumerable<VehicleResource>))]
    public async Task<IActionResult> GetAllVehicles(CancellationToken cancellationToken)
    {
        var getAllVehiclesQuery = new GetAllVehiclesQuery();
        var vehicles = await vehicleQueryService.Handle(getAllVehiclesQuery, cancellationToken);
        var vehicleResources = vehicles.Select(VehicleResourceFromEntityAssembler.ToResourceFromEntity);
        return Ok(vehicleResources);
    }
}