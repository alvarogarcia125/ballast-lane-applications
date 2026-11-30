namespace Tours.Application.Exceptions;

/// <summary>Base for application errors that the API maps to an HTTP status.</summary>
public abstract class AppException : Exception
{
    protected AppException(string code, string message)
        : base(message)
    {
        Code = code;
    }

    public string Code { get; }
}
