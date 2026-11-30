using Tours.Infrastructure.Security;

namespace Tours.Infrastructure.Tests.Security;

public class Pbkdf2PasswordHasherTests
{
    private readonly Pbkdf2PasswordHasher _sut = new();

    [Fact]
    public void Hash_NeverContainsThePassword_AndIsSalted()
    {
        var first = _sut.Hash("Passw0rd!");
        var second = _sut.Hash("Passw0rd!");

        Assert.DoesNotContain("Passw0rd!", first);
        Assert.StartsWith("PBKDF2-SHA256$", first);
        Assert.NotEqual(second, first);
    }

    [Fact]
    public void Verify_CorrectPassword_ReturnsTrue()
    {
        Assert.True(_sut.Verify("Passw0rd!", _sut.Hash("Passw0rd!")));
    }

    [Fact]
    public void Verify_WrongPassword_ReturnsFalse()
    {
        Assert.False(_sut.Verify("passw0rd!", _sut.Hash("Passw0rd!")));
    }

    [Theory]
    [InlineData("")]
    [InlineData("plain-text")]
    [InlineData("PBKDF2-SHA256$abc$salt$hash")]
    [InlineData("PBKDF2-SHA256$1000$not base64$also not")]
    public void Verify_MalformedHash_ReturnsFalse(string hash)
    {
        Assert.False(_sut.Verify("Passw0rd!", hash));
    }
}
