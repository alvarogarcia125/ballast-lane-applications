using Tours.Application.DTOs;
using Tours.Application.Validation;

namespace Tours.Application.Tests.Validation;

public class AuthRequestValidatorsTests
{
    private readonly RegisterRequestValidator _register = new();

    [Theory]
    [InlineData("Passw0rd")]
    [InlineData("abc12345")]
    public void Register_StrongPassword_Passes(string password)
    {
        Assert.True(_register.Validate(new RegisterRequest { FullName = "Ana", Email = "ana@x.com", Password = password }).IsValid);
    }

    [Theory]
    [InlineData("")]
    [InlineData("short1")]
    [InlineData("onlyletters")]
    [InlineData("12345678")]
    public void Register_WeakPassword_Fails(string password)
    {
        var result = _register.Validate(new RegisterRequest { FullName = "Ana", Email = "ana@x.com", Password = password });
        Assert.All(result.Errors, e => Assert.True(e.PropertyName == "Password"));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void Register_MissingNameAndBadEmail_Fail()
    {
        var result = _register.Validate(new RegisterRequest { FullName = " ", Email = "nope", Password = "Passw0rd" });
        Assert.Equivalent(new[] { "FullName", "Email" }, result.Errors.Select(e => e.PropertyName));
    }

    [Fact]
    public void Login_RequiresEmailAndPassword()
    {
        Assert.Equal(2, new LoginRequestValidator().Validate(new LoginRequest()).Errors.Count);
    }
}
