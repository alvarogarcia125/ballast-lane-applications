namespace Tours.Application.DTOs;

public sealed record AuthResponse(string AccessToken, DateTime ExpiresAt, UserDto User);
