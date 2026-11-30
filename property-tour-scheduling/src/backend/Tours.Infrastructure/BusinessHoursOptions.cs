namespace Tours.Infrastructure;

public sealed class BusinessHoursOptions
{
    public const string SectionName = "BusinessHours";

    /// <summary>IANA id (works on Windows and Linux in .NET 6+).</summary>
    public string TimeZone { get; set; } = "America/Bogota";

    public TimeOnly OpensAt { get; set; } = new(9, 0);

    public TimeOnly ClosesAt { get; set; } = new(18, 0);
}
