using GeoTab.FleetManagement.Platform.u202419483.Fleet.Domain.Model.Aggregates;
using Microsoft.EntityFrameworkCore;

namespace GeoTab.FleetManagement.Platform.u202419483.Fleet.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

/// <summary>Extension methods that configure the EF Core mapping for the Fleet bounded context.</summary>
/// <remarks>Giancarlo Verastigue Martinez</remarks>
public static class ModelBuilderExtensions
{
    /// <summary>Applies the entity mapping rules for the Fleet bounded context (currently <see cref="Vehicle" />).</summary>
    /// <param name="builder">The EF Core model builder being configured.</param>
    public static void ApplyFleetConfiguration(this ModelBuilder builder)
    {
        builder.Entity<Vehicle>().HasKey(v => v.Id);
        builder.Entity<Vehicle>().Property(v => v.Id).IsRequired().ValueGeneratedOnAdd();
        builder.Entity<Vehicle>().Property(v => v.VinNumber).IsRequired().HasMaxLength(50);
        builder.Entity<Vehicle>().HasIndex(v => v.VinNumber).IsUnique();
        builder.Entity<Vehicle>().Property(v => v.Model).IsRequired().HasMaxLength(128);
        builder.Entity<Vehicle>().Property(v => v.LastReportId);
        
       // builder.Entity<Vehicle>().Property(v => v.ActivePeriod.StartDate).IsRequired().HasMaxLength(128);
      //  builder.Entity<Vehicle>().Property(v => v.ActivePeriod.EndDate).IsRequired().HasMaxLength(128);
      builder.Entity<Vehicle>().ComplexProperty(vehicle => vehicle.ActivePeriod, period =>
      {
          period.Property(p => p.StartDate)
              
              .HasConversion(date => date.ToDateTime(TimeOnly.MinValue), dateTime => DateOnly.FromDateTime(dateTime))
              .IsRequired();
          period.Property(p => p.EndDate)
              
              .HasConversion(date => date.ToDateTime(TimeOnly.MinValue), dateTime => DateOnly.FromDateTime(dateTime))
              .IsRequired();
      });
        
        // MaintenanceStatus is a computed domain invariant, never persisted.
        builder.Entity<Vehicle>().Ignore(v => v.MaintenanceStatus);
    }
}