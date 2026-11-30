namespace Tours.Application.Exceptions;

/// <summary>401, e.g. wrong email or password.</summary>
public sealed class UnauthorizedException(string code, string message) : AppException(code, message);
