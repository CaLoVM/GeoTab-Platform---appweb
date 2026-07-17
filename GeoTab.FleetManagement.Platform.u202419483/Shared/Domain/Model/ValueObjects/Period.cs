namespace GeoTab.FleetManagement.Platform.u202419483.Shared.Domain.Model.ValueObjects;

public class Period
{
    
    /// <summary>
    ///     Creates a new <see cref="Period" />.
    /// </summary>
    /// <param name="startDate">The start date.</param>
    /// <param name="endDate">The end date. Must be greater than <paramref name="startDate" />.</param>
    /// <exception cref="ArgumentException">Thrown when endDate is less than or equal to startDate.</exception>
    /// <remarks>Giancarlo Verastigue Martinez</remarks>
    public Period(DateOnly startDate, DateOnly endDate)
    {
        if (endDate <= startDate)
            throw new ArgumentException("EndDate must be greater than StartDate.");
        StartDate = startDate;
        EndDate = endDate;
    }

 
    
    /// <summary>Gets the start date of the validity period.</summary>
    public DateOnly StartDate { get; private set; }

    /// <summary>Gets the end date of the validity period.</summary>
    public DateOnly EndDate { get; private set; }

    /// <summary>Protected constructor for EF Core.</summary>
    public Period()
    {
        StartDate = default;
        EndDate = default;
    }
    
}