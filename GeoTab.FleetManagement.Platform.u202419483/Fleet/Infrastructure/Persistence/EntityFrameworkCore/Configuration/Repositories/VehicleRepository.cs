using GeoTab.FleetManagement.Platform.u202419483.Fleet.Domain.Model.Aggregates;
using GeoTab.FleetManagement.Platform.u202419483.Fleet.Domain.Repositories;
using GeoTab.FleetManagement.Platform.u202419483.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using GeoTab.FleetManagement.Platform.u202419483.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

namespace GeoTab.FleetManagement.Platform.u202419483.Fleet.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Repositories;

/// <summary>EF Core implementation of <see cref="IVehicleRepository" />, built on the generic <see cref="BaseRepository{TEntity}" />.</summary>
/// <param name="context">The database context used to access <see cref="Vehicle" /> data.</param>
/// <remarks>Giancarlo Verastigue Martinez</remarks>
public class VehicleRepository(AppDbContext context) : BaseRepository<Vehicle>(context), IVehicleRepository
{

}