using TaskManagement.Application.Auth;
using TaskManagement.Domain.Users;

namespace TaskManagement.Application.Abstractions;

public interface ITokenService
{
    AuthResponse CreateToken(User user);
}
