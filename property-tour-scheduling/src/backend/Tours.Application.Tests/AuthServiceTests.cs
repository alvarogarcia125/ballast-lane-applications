using FluentValidation;
using NSubstitute;
using Tours.Application.Interfaces;
using Tours.Application.Exceptions;
using Tours.Application.DTOs;
using Tours.Application.Services;
using Tours.Application.Validation;
using Tours.Domain.Users;
using static Tours.Application.Tests.TestData;

namespace Tours.Application.Tests;

public class AuthServiceTests
{
    private readonly IUserRepository _users = Substitute.For<IUserRepository>();
    private readonly IUnitOfWork _uow = Substitute.For<IUnitOfWork>();
    private readonly IPasswordHasher _hasher = Substitute.For<IPasswordHasher>();
    private readonly ITokenService _tokens = Substitute.For<ITokenService>();
    private readonly AuthService _sut;

    public AuthServiceTests()
    {
        _hasher.Hash(Arg.Any<string>()).Returns(ci => "hashed:" + ci.Arg<string>());
        _hasher.Verify(Arg.Any<string>(), Arg.Any<string>()).Returns(ci => ci.ArgAt<string>(1) == "hashed:" + ci.ArgAt<string>(0));
        _tokens.Issue(Arg.Any<User>()).Returns(new AccessToken("jwt", Now.AddHours(1)));
        _sut = new AuthService(_users, _uow, _hasher, _tokens, Clock(), new RegisterRequestValidator(), new LoginRequestValidator());
    }

    [Fact]
    public async Task RegisterAsync_StoresHashedPasswordAndReturnsToken()
    {
        var result = await _sut.RegisterAsync(
            new RegisterRequest { Email = "Ana@Example.com", Password = "Passw0rd!", FullName = "Ana Agent" },
            CancellationToken.None);

        _users.Received(1).Add(Arg.Is<User>(u => u.Email == "ana@example.com" && u.Password == "hashed:Passw0rd!"));
        await _uow.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        Assert.Equal("jwt", result.AccessToken);
        Assert.Equal("ana@example.com", result.User.Email);
    }

    [Fact]
    public async Task RegisterAsync_EmailTaken_ThrowsConflict()
    {
        _users.EmailExistsAsync("ana@example.com", Arg.Any<CancellationToken>()).Returns(true);

        var ex = await Assert.ThrowsAsync<ConflictException>(() => _sut.RegisterAsync(
            new RegisterRequest { Email = "ana@example.com", Password = "Passw0rd!", FullName = "Ana" },
            CancellationToken.None));

        Assert.Equal(UserErrors.EmailTaken, ex.Code);
    }

    [Theory]
    [InlineData("short1")]
    [InlineData("onlyletters")]
    [InlineData("12345678")]
    public async Task RegisterAsync_WeakPassword_Throws(string password)
    {
        var ex = await Assert.ThrowsAsync<ValidationException>(() => _sut.RegisterAsync(
            new RegisterRequest { Email = "ana@example.com", Password = password, FullName = "Ana" },
            CancellationToken.None));

        Assert.Equal(new[] { "Password" }, ex.Errors.Select(e => e.PropertyName).Distinct());
        _users.DidNotReceive().Add(Arg.Any<User>());
    }

    [Fact]
    public async Task LoginAsync_ValidCredentials_ReturnsToken()
    {
        _users.FindByEmailAsync("ana@example.com", Arg.Any<CancellationToken>())
            .Returns(new User("ana@example.com", "hashed:Passw0rd!", "Ana", Now));

        var result = await _sut.LoginAsync(new LoginRequest { Email = " ANA@example.com", Password = "Passw0rd!" }, CancellationToken.None);

        Assert.Equal("jwt", result.AccessToken);
    }

    [Fact]
    public async Task LoginAsync_WrongPassword_ThrowsUnauthorized()
    {
        _users.FindByEmailAsync("ana@example.com", Arg.Any<CancellationToken>())
            .Returns(new User("ana@example.com", "hashed:Passw0rd!", "Ana", Now));

        await Assert.ThrowsAsync<UnauthorizedException>(
            () => _sut.LoginAsync(new LoginRequest { Email = "ana@example.com", Password = "nope" }, CancellationToken.None));
    }

    [Fact]
    public async Task LoginAsync_UnknownEmail_ThrowsSameUnauthorized()
    {
        var ex = await Assert.ThrowsAsync<UnauthorizedException>(
            () => _sut.LoginAsync(new LoginRequest { Email = "ghost@example.com", Password = "Passw0rd!" }, CancellationToken.None));

        Assert.Equal(UserErrors.InvalidCredentials, ex.Code);
    }
}
