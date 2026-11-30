namespace TaskManagement.Application.Common;

public class DuplicateEmailException : Exception
{
    public DuplicateEmailException(string message)
        : base(message)
    {
    }

    public DuplicateEmailException()
    {
    }

    public DuplicateEmailException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
