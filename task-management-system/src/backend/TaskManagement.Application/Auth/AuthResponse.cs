namespace TaskManagement.Application.Auth;

public record AuthResponse(string AccessToken, DateTime ExpiresAt);
