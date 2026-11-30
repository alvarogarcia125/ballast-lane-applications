using TaskManagement.Application.Common;
using TaskManagement.Domain.Users;
using TaskManagement.Infrastructure.Repositories;

namespace TaskManagement.Infrastructure.Tests;

[Collection(SqlServerTestGroup.Name)]
public class UserRepositoryTests
{
    private static readonly DateTime Now = new(2026, 11, 30, 15, 0, 0, DateTimeKind.Utc);
    private readonly SqlServerFixture _fixture;

    public UserRepositoryTests(SqlServerFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task SaveChangesAsync_DuplicateEmail_ThrowsDuplicateEmail()
    {
        var email = $"{Guid.NewGuid():N}@test.dev";
        await using (var db = _fixture.CreateContext())
        {
            var repository = new UserRepository(db);
            repository.Add(new User(email, "hash", "First", Now));
            await repository.SaveChangesAsync(CancellationToken.None);
        }

        await using var second = _fixture.CreateContext();
        var secondRepository = new UserRepository(second);
        secondRepository.Add(new User(email, "hash", "Second", Now));

        await Assert.ThrowsAsync<DuplicateEmailException>(() => secondRepository.SaveChangesAsync(CancellationToken.None));
    }

    [Fact]
    public async Task GetByEmailAsync_ExistingUser_ReturnsIt()
    {
        var email = $"{Guid.NewGuid():N}@test.dev";
        await using (var db = _fixture.CreateContext())
        {
            db.Users.Add(new User(email, "hash", "Ana", Now));
            await db.SaveChangesAsync();
        }

        await using var read = _fixture.CreateContext();
        var user = await new UserRepository(read).GetByEmailAsync(email, CancellationToken.None);

        Assert.NotNull(user);
        Assert.True(await new UserRepository(read).EmailExistsAsync(email, CancellationToken.None));
    }
}
