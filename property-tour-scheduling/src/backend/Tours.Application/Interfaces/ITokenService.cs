using Tours.Domain.Users;

namespace Tours.Application.Interfaces;

public interface ITokenService
{
    AccessToken Issue(User user);
}

public sealed record AccessToken(string Token, DateTime ExpiresAt);
