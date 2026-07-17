using GeoTab.FleetManagement.Platform.u202419483.Fleet.Domain.Model.Aggregates;
using GeoTab.FleetManagement.Platform.u202419483.Shared.Domain.Model.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace GeoTab.FleetManagement.Platform.u202419483.Fleet.Infrastructure.Persistence.EntityFrameworkCore.Seeding;

/// <summary>
///     Populates the <see cref="Vehicle" /> table with the initial data set required by the
///     Fleet bounded context, via EF Core's <c>UseSeeding</c>/<c>UseAsyncSeeding</c> configuration hooks.
/// </summary>
/// <remarks>Giancarlo Verastigue Martinez</remarks>
public static class VehicleSeeder
{
    /// <summary>Synchronously seeds the initial vehicles if none exist yet.</summary>
    /// <param name="context">The database context being seeded.</param>
    public static void Seed(DbContext context)
    {
        if (context.Set<Vehicle>().Any()) return;

        context.Set<Vehicle>().AddRange(BuildSeedVehicles());
        context.SaveChanges();
    }

    /// <summary>Asynchronously seeds the initial vehicles if none exist yet.</summary>
    /// <param name="context">The database context being seeded.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    public static async Task SeedAsync(DbContext context, CancellationToken cancellationToken)
    {
        if (await context.Set<Vehicle>().AnyAsync(cancellationToken)) return;

        await context.Set<Vehicle>().AddRangeAsync(BuildSeedVehicles(), cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    private static IEnumerable<Vehicle> BuildSeedVehicles()
    {
        return
        [
            new Vehicle("VIN-10001", "Truck-A", new Period(new DateOnly(2026, 1, 1), new DateOnly(2027, 12, 31))),
            new Vehicle("VIN-10002", "Van-B", new Period(new DateOnly(2026, 1, 1), new DateOnly(2028, 6, 15))),
            new Vehicle("VIN-10003", "Sedan-C", new Period(new DateOnly(2026, 2, 1), new DateOnly(2027, 2, 1))),
            new Vehicle("VIN-10004", "Truck-D", new Period(new DateOnly(2026, 3, 15), new DateOnly(2029, 3, 15))),
            new Vehicle("VIN-10005", "Van-E", new Period(new DateOnly(2026, 5, 10), new DateOnly(2030, 5, 10)))
        ];
    }
}
