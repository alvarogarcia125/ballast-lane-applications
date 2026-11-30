using Tours.Domain.Helpers;
using Tours.Domain.Users;
using static Tours.Domain.Tests.TestData;

namespace Tours.Domain.Tests.Users;

public class UserTests
{
    [Fact]
    public void Register_NormalizesEmailAndName()
    {
        var user = new User("  Agent@Example.COM ", "hash", "  Ana Agent ", Now);

        Assert.Equal("agent@example.com", user.Email);
        Assert.Equal("Ana Agent", user.FullName);
        Assert.Equal("hash", user.Password);
        Assert.Equal(Now, user.CreatedAt);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("not-an-email")]
    [InlineData("a@b@c.com")]
    public void Register_InvalidEmail_Throws(string? email)
    {
        var ex = Assert.Throws<DomainException>(() => new User(email, "hash", "Ana", Now));
        Assert.Equal(UserErrors.Invalid, ex.Code);
    }

    [Fact]
    public void Register_MissingName_Throws()
    {
        var ex = Assert.Throws<DomainException>(() => new User("a@b.com", "hash", " ", Now));
        Assert.Equal(UserErrors.Invalid, ex.Code);
    }

    [Fact]
    public void Register_MissingHash_Throws()
    {
        Assert.Throws<ArgumentException>(() => new User("a@b.com", "", "Ana", Now));
    }
}
