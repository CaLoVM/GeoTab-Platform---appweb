using GeoTab.FleetManagement.Platform.u202419483.Telemetry.Domain.Model.Aggregates;
using Microsoft.EntityFrameworkCore;

namespace GeoTab.FleetManagement.Platform.u202419483.Telemetry.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

/// <summary>Extension methods that configure the EF Core mapping for the Telemetry bounded context.</summary>
/// <remarks>Giancarlo Verastigue Martinez</remarks>
public static class ModelBuilderExtensions
{
    /// <summary>Applies the entity mapping rules for the Telemetry bounded context (currently <see cref="TelemetryReport" />).</summary>
    /// <param name="builder">The EF Core model builder being configured.</param>
    public static void ApplyTelemetryConfiguration(this ModelBuilder builder)
    {
        builder.Entity<TelemetryReport>().HasKey(t => t.Id);
        builder.Entity<TelemetryReport>().Property(t => t.Id).IsRequired().ValueGeneratedOnAdd();
        builder.Entity<TelemetryReport>().Property(t => t.VehicleId).IsRequired();
        builder.Entity<TelemetryReport>().Property(t => t.FuelLevel).IsRequired().HasMaxLength(128);
        builder.Entity<TelemetryReport>().Property(t => t.ReportStatus).HasConversion<string>().IsRequired().HasMaxLength(128);
        builder.Entity<TelemetryReport>().Property(t => t.ReportedAt).IsRequired();

    }
}