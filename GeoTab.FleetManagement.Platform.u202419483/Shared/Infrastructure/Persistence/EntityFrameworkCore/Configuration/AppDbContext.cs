
using GeoTab.FleetManagement.Platform.u202419483.Fleet.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using GeoTab.FleetManagement.Platform.u202419483.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using GeoTab.FleetManagement.Platform.u202419483.Shared.Infrastructure.Persistence.EntityFrameworkCore.Interceptors;
using GeoTab.FleetManagement.Platform.u202419483.Telemetry.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using Microsoft.EntityFrameworkCore;

namespace GeoTab.FleetManagement.Platform.u202419483.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;

/// <summary>
///     Application database context for the Learning Center Platform
/// </summary>
/// <param name="options">
///     The options for the database context
/// </param>
/// <remarks>Giancarlo Verastigue Martinez</remarks>
public class AppDbContext(DbContextOptions options) : DbContext(options)
{

    /// <summary>Configures the EF Core provider options, including the audit-timestamp interceptor.</summary>
    /// <param name="builder">The options builder for the database context.</param>
    protected override void OnConfiguring(DbContextOptionsBuilder builder)
    {
        // Apply audit timestamp interceptor for all IAuditableEntity implementations
        builder.AddInterceptors(new AuditableEntityInterceptor());
        base.OnConfiguring(builder);
    }

    /// <summary>
    ///     On creating the database model
    /// </summary>
    /// <remarks>
    ///     This method is used to create the database model for the application.
    /// </remarks>
    /// <param name="builder">
    ///     The model builder for the database context
    /// </param>
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        

        // Telemetry Context
        builder.ApplyTelemetryConfiguration();
        
        // Fleet Context
        builder.ApplyFleetConfiguration();

        

        // General Naming Convention for the database objects
        builder.UseSnakeCaseNamingConvention();
    }
}