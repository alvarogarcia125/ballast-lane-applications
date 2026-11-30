using TaskManagement.Infrastructure.Security;

namespace TaskManagement.Infrastructure.Tests;

public class PasswordHasherTests
{
    [Fact]
    public void Hash_ThenVerify_AcceptsOnlyTheRightPassword()
    {
        var hasher = new PasswordHasher();

        var hash = hasher.Hash("Secret123!");

        Assert.NotEqual("Secret123!", hash);
        Assert.True(hasher.Verify(hash, "Secret123!"));
        Assert.False(hasher.Verify(hash, "secret123!"));
    }
}
