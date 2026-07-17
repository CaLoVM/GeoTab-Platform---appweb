using GeoTab.FleetManagement.Platform.u202419483.Shared.Domain.Model.Entities;
using GeoTab.FleetManagement.Platform.u202419483.Telemetry.Domain.Model.Commands;
using GeoTab.FleetManagement.Platform.u202419483.Telemetry.Domain.Model.ValueObjects;

namespace GeoTab.FleetManagement.Platform.u202419483.Telemetry.Domain.Model.Aggregates;

/// <summary>
///     Aggregate root of the Telemetry bounded context. Represents a single telemetry report
///     submitted for a vehicle, capturing its fuel level, processing status and report timestamp.
/// </summary>
/// <remarks>Giancarlo Verastigue Martinez</remarks>
public class TelemetryReport : IAuditableEntity
{
    /// <summary>Creates an empty telemetry report with default values, required by EF Core materialization.</summary>
    public TelemetryReport()
    {

        FuelLevel = string.Empty;
        ReportStatus = EReportStatus.InProgress;
        ReportedAt = DateTimeOffset.Now;
    }

    /// <summary>Creates a new telemetry report for the given vehicle.</summary>
    /// <param name="vehicleId">The identifier of the vehicle the report belongs to.</param>
    /// <param name="fuelLevel">The fuel level captured by the report.</param>
    /// <param name="reportStatus">The processing status of the report.</param>
    /// <param name="reportedAt">The date and time at which the report was generated.</param>
    public TelemetryReport(
        int vehicleId,
        string fuelLevel,
        EReportStatus reportStatus,
        DateTimeOffset reportedAt) : this()

    {
        VehicleId = vehicleId;
        FuelLevel = fuelLevel;
        ReportStatus = reportStatus;
        ReportedAt = reportedAt;
    }


    /// <summary>Creates a new telemetry report from the data carried by a <see cref="CreateTelemetryReportCommand" />.</summary>
    /// <param name="command">The command holding the data required to create the report.</param>
    public TelemetryReport(CreateTelemetryReportCommand command)
        : this(command.VehicleId, command.FuelLevel, command.ReportStatus, command.ReportedAt)
    {

    }

    /// <summary>The UTC timestamp at which the report record was created.</summary>
    public DateTimeOffset? CreatedAt { get; set; }

    /// <summary>The UTC timestamp at which the report record was last updated.</summary>
    public DateTimeOffset? UpdatedAt { get; set; }

    /// <summary>The surrogate primary key of the report.</summary>
    public int Id { get;  }

    /// <summary>The identifier of the vehicle this report belongs to.</summary>
    public int VehicleId { get; private set; }

    /// <summary>The fuel level captured by the report.</summary>
    public string FuelLevel { get; private set; }

    /// <summary>The processing status of the report.</summary>
    public EReportStatus ReportStatus { get; private set; }

    /// <summary>The date and time at which the report was generated.</summary>
    public DateTimeOffset ReportedAt { get; private set; }
}