using GeoTab.FleetManagement.Platform.u202419483.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using GeoTab.FleetManagement.Platform.u202419483.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using GeoTab.FleetManagement.Platform.u202419483.Telemetry.Domain.Model.Aggregates;
using GeoTab.FleetManagement.Platform.u202419483.Telemetry.Domain.Repositories;

namespace GeoTab.FleetManagement.Platform.u202419483.Telemetry.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Repositories;

/// <summary>EF Core implementation of <see cref="ITelemetryReportRepository" />, built on the generic <see cref="BaseRepository{TEntity}" />.</summary>
/// <param name="context">The database context used to access <see cref="TelemetryReport" /> data.</param>
/// <remarks>Giancarlo Verastigue Martinez</remarks>
public class TelemetryReportRepository(AppDbContext context) : BaseRepository<TelemetryReport>(context), ITelemetryReportRepository
{

}