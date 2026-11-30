namespace Tours.Application.Exceptions;

/// <summary>404. Also used for resources owned by someone else, so their existence isn't leaked.</summary>
public sealed class NotFoundException(string code, string message) : AppException(code, message);
