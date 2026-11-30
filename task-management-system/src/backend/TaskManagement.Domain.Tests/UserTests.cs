using TaskManagement.Domain.Common;
using TaskManagement.Domain.Users;

namespace TaskManagement.Domain.Tests;

public class UserTests
{
    private static readonly DateTime Now = new(2026, 11, 30, 15, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Constructor_NormalizesEmail()
    {
        var user = new User("  Ana@Example.COM ", "hash", "Ana", Now);

        Assert.Equal("ana@example.com", user.Email);
    }

    [Theory]
    [InlineData("", "hash", "Ana")]
    [InlineData("a@b.com", "", "Ana")]
    [InlineData("a@b.com", "hash", " ")]
    public void Constructor_MissingData_Throws(string email, string hash, string name)
    {
        Assert.Throws<DomainException>(() => new User(email, hash, name, Now));
    }
}
