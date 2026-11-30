using NSubstitute;
using TaskManagement.Application.Abstractions;
using TaskManagement.Application.Auth;
using TaskManagement.Application.Common;
using TaskManagement.Domain.Users;

namespace TaskManagement.Application.Tests.Auth;

public class AuthServiceTests
{
    private static readonly DateTime Now = new(2026, 11, 30, 15, 0, 0, DateTimeKind.Utc);

    private readonly IUserRepository _users = Substitute.For<IUserRepository>();
    private readonly IPasswordHasher _hasher = Substitute.For<IPasswordHasher>();
    private readonly ITokenService _tokens = Substitute.For<ITokenService>();
    private readonly AuthService _service;

    public AuthServiceTests()
    {
        _hasher.Hash(Arg.Any<string>()).Returns("hashed");
        _service = new AuthService(_users, _hasher, _tokens, new FixedClock(Now), new RegisterRequestValidator(), new LoginRequestValidator());
    }

    [Fact]
    public async Task RegisterAsync_NewEmail_StoresHashNotPassword()
    {
        var response = await _service.RegisterAsync(new RegisterRequest("Ana@Example.com", "Secret123!", "Ana"), CancellationToken.None);

        _users.Received(1).Add(Arg.Is<User>(u => u.Password == "hashed" && u.Email == "ana@example.com"));
        Assert.Equal("ana@example.com", response.Email);
    }

    [Fact]
    public async Task RegisterAsync_EmailDifferingOnlyInCase_ThrowsDuplicate()
    {
        _users.EmailExistsAsync("ana@example.com", Arg.Any<CancellationToken>()).Returns(true);

        await Assert.ThrowsAsync<DuplicateEmailException>(() =>
            _service.RegisterAsync(new RegisterRequest("ANA@example.com", "Secret123!", "Ana"), CancellationToken.None));
    }

    [Fact]
    public async Task RegisterAsync_ShortPassword_ThrowsValidation()
    {
        await Assert.ThrowsAsync<FluentValidation.ValidationException>(() =>
            _service.RegisterAsync(new RegisterRequest("a@b.com", "short", "Ana"), CancellationToken.None));
    }

    [Fact]
    public async Task LoginAsync_UnknownEmail_ThrowsInvalidCredentials()
    {
        await Assert.ThrowsAsync<InvalidCredentialsException>(() =>
            _service.LoginAsync(new LoginRequest("nobody@b.com", "Secret123!"), CancellationToken.None));
    }

    [Fact]
    public async Task LoginAsync_WrongPassword_ThrowsSameInvalidCredentials()
    {
        _users.GetByEmailAsync("ana@example.com", Arg.Any<CancellationToken>()).Returns(new User("ana@example.com", "hashed", "Ana", Now));
        _hasher.Verify("hashed", "wrong-password").Returns(false);

        var ex = await Assert.ThrowsAsync<InvalidCredentialsException>(() =>
            _service.LoginAsync(new LoginRequest("ana@example.com", "wrong-password"), CancellationToken.None));
        Assert.Equal("Invalid email or password.", ex.Message);
    }

    [Fact]
    public async Task LoginAsync_ValidCredentials_ReturnsToken()
    {
        var user = new User("ana@example.com", "hashed", "Ana", Now);
        _users.GetByEmailAsync("ana@example.com", Arg.Any<CancellationToken>()).Returns(user);
        _hasher.Verify("hashed", "Secret123!").Returns(true);
        _tokens.CreateToken(user).Returns(new AuthResponse("token", Now.AddHours(1)));

        var response = await _service.LoginAsync(new LoginRequest("Ana@Example.com", "Secret123!"), CancellationToken.None);

        Assert.Equal("token", response.AccessToken);
    }
}
