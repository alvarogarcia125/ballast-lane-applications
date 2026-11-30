using FluentValidation;
using TaskManagement.Application.Abstractions;
using TaskManagement.Application.Common;
using TaskManagement.Domain.Users;

namespace TaskManagement.Application.Auth;

public class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _hasher;
    private readonly ITokenService _tokens;
    private readonly IClock _clock;
    private readonly IValidator<RegisterRequest> _registerValidator;
    private readonly IValidator<LoginRequest> _loginValidator;

    public AuthService(
        IUserRepository users,
        IPasswordHasher hasher,
        ITokenService tokens,
        IClock clock,
        IValidator<RegisterRequest> registerValidator,
        IValidator<LoginRequest> loginValidator)
    {
        _users = users;
        _hasher = hasher;
        _tokens = tokens;
        _clock = clock;
        _registerValidator = registerValidator;
        _loginValidator = loginValidator;
    }

    public async Task<UserResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        await _registerValidator.ValidateAndThrowAsync(request, cancellationToken);

        var email = User.NormalizeEmail(request.Email);
        if (await _users.EmailExistsAsync(email, cancellationToken))
        {
            throw new DuplicateEmailException("An account with this email already exists.");
        }

        var user = new User(email, _hasher.Hash(request.Password), request.FullName, _clock.UtcNow);
        _users.Add(user);
        await _users.SaveChangesAsync(cancellationToken);
        return new UserResponse(user.Id, user.Email, user.FullName);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        await _loginValidator.ValidateAndThrowAsync(request, cancellationToken);

        var user = await _users.GetByEmailAsync(User.NormalizeEmail(request.Email), cancellationToken);

        // Same error for unknown email and wrong password, so accounts cannot be enumerated.
        if (user is null || !_hasher.Verify(user.Password, request.Password))
        {
            throw new InvalidCredentialsException("Invalid email or password.");
        }

        return _tokens.CreateToken(user);
    }
}
