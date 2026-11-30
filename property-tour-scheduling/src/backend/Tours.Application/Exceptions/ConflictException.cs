namespace Tours.Application.Exceptions;

/// <summary>409, e.g. a double booking or a taken email.</summary>
public sealed class ConflictException(string code, string message) : AppException(code, message);
