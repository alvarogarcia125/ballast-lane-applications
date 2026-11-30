using FluentValidation;
using Tours.Application.Interfaces;
using Tours.Application.Exceptions;
using Tours.Application.DTOs;
using Tours.Domain.Helpers;
using Tours.Domain.Users;

namespace Tours.Application.Services;

public sealed class AuthService(
    IUserRepository users,
    IUnitOfWork unitOfWork,
    IPasswordHasher hasher,
    ITokenService tokens,
    TimeProvider timeProvider,
    IValidator<RegisterRequest> registerValidator,
    IValidator<LoginRequest> loginValidator)
{
    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken ct)
    {
        await registerValidator.ValidateAndThrowAsync(request, ct);
        var email = EmailAddress.Normalize(request.Email, UserErrors.Invalid);

        if (await users.EmailExistsAsync(email, ct))
        {
            throw new ConflictException(UserErrors.EmailTaken, "An account with this email already exists.");
        }

        var user = new User(email, hasher.Hash(request.Password), request.FullName, timeProvider.GetUtcNow().UtcDateTime);
        users.Add(user);
        await unitOfWork.SaveChangesAsync(ct);

        return Respond(user);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct)
    {
        await loginValidator.ValidateAndThrowAsync(request, ct);
        var email = request.Email?.Trim().ToLowerInvariant() ?? string.Empty;
        var user = await users.FindByEmailAsync(email, ct);

        // Same error for unknown email and wrong password, so accounts can't be enumerated.
        if (user is null || !hasher.Verify(request.Password ?? string.Empty, user.Password))
        {
            throw new UnauthorizedException(UserErrors.InvalidCredentials, "Invalid email or password.");
        }

        return Respond(user);
    }

    private AuthResponse Respond(User user)
    {
        var token = tokens.Issue(user);
        return new AuthResponse(token.Token, token.ExpiresAt, new UserDto(user.Id, user.Email, user.FullName));
    }
}
