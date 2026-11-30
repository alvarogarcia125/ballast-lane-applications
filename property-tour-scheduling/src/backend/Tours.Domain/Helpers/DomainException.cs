namespace Tours.Domain.Helpers;

/// <summary>
/// Raised when a business rule is violated. The API maps it to 400 Bad Request
/// (or to a more specific status for the subclasses).
/// </summary>
public class DomainException : Exception
{
    public DomainException(string code, string message)
        : base(message)
    {
        Code = code;
    }

    /// <summary>Stable, machine-readable error code (e.g. "tour.outside_business_hours").</summary>
    public string Code { get; }
}
