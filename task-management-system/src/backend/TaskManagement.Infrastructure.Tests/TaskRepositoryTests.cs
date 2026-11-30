using TaskManagement.Application.Common;
using TaskManagement.Application.Tasks;
using TaskManagement.Domain.Tasks;
using TaskManagement.Domain.Users;
using TaskManagement.Infrastructure.Repositories;

namespace TaskManagement.Infrastructure.Tests;

[Collection(SqlServerTestGroup.Name)]
public class TaskRepositoryTests
{
    private static readonly DateTime Now = new(2026, 11, 30, 15, 0, 0, DateTimeKind.Utc);
    private static readonly DateOnly Today = DateOnly.FromDateTime(Now);
    private readonly SqlServerFixture _fixture;

    public TaskRepositoryTests(SqlServerFixture fixture)
    {
        _fixture = fixture;
    }

    private async Task<int> CreateUserAsync()
    {
        await using var db = _fixture.CreateContext();
        var user = new User($"{Guid.NewGuid():N}@test.dev", "hash", "Test", Now);
        db.Users.Add(user);
        await db.SaveChangesAsync();
        return user.Id;
    }

    private async Task<TaskItem> CreateTaskAsync(int userId, DateOnly? dueDate = null)
    {
        await using var db = _fixture.CreateContext();
        var repository = new TaskRepository(db);
        var task = new TaskItem(userId, "Task", null, dueDate, Today, Now);
        repository.Add(task);
        await repository.SaveChangesAsync(CancellationToken.None);
        return task;
    }

    [Fact]
    public async Task GetForUserAsync_TaskOfAnotherUser_ReturnsNull()
    {
        var owner = await CreateUserAsync();
        var other = await CreateUserAsync();
        var task = await CreateTaskAsync(owner);

        await using var db = _fixture.CreateContext();
        var repository = new TaskRepository(db);

        Assert.NotNull(await repository.GetForUserAsync(task.Id, owner, CancellationToken.None));
        Assert.Null(await repository.GetForUserAsync(task.Id, other, CancellationToken.None));
    }

    [Fact]
    public async Task ListForUserAsync_ReturnsOnlyOwnTasksPagedAndFiltered()
    {
        var owner = await CreateUserAsync();
        var other = await CreateUserAsync();
        await CreateTaskAsync(owner, Today.AddDays(1));
        await CreateTaskAsync(owner, Today.AddDays(5));
        await CreateTaskAsync(owner);
        await CreateTaskAsync(other, Today.AddDays(1));

        await using var db = _fixture.CreateContext();
        var repository = new TaskRepository(db);

        var page = await repository.ListForUserAsync(owner, new TaskQuery(null, null, 1, 2), CancellationToken.None);
        Assert.Equal(3, page.TotalCount);
        Assert.Equal(2, page.Items.Count);
        Assert.Equal(Today.AddDays(1), page.Items[0].DueDate);

        var dueSoon = await repository.ListForUserAsync(owner, new TaskQuery(TaskItemStatus.Pending, Today.AddDays(2), 1, 20), CancellationToken.None);
        Assert.Single(dueSoon.Items);

        var pastEnd = await repository.ListForUserAsync(owner, new TaskQuery(null, null, 5, 20), CancellationToken.None);
        Assert.Empty(pastEnd.Items);
        Assert.Equal(3, pastEnd.TotalCount);
    }

    [Fact]
    public async Task SaveChangesAsync_StaleRowVersion_ThrowsConcurrencyConflict()
    {
        var owner = await CreateUserAsync();
        var created = await CreateTaskAsync(owner);
        var staleVersion = created.RowVersion;

        await using (var first = _fixture.CreateContext())
        {
            var repository = new TaskRepository(first);
            var task = (await repository.GetForUserAsync(created.Id, owner, CancellationToken.None))!;
            repository.SetExpectedRowVersion(task, staleVersion);
            task.ChangeStatus(TaskItemStatus.InProgress, Now);
            await repository.SaveChangesAsync(CancellationToken.None);
        }

        await using var second = _fixture.CreateContext();
        var secondRepository = new TaskRepository(second);
        var sameTask = (await secondRepository.GetForUserAsync(created.Id, owner, CancellationToken.None))!;
        secondRepository.SetExpectedRowVersion(sameTask, staleVersion);
        sameTask.ChangeStatus(TaskItemStatus.Done, Now);

        await Assert.ThrowsAsync<ConcurrencyConflictException>(() => secondRepository.SaveChangesAsync(CancellationToken.None));
    }

    [Fact]
    public async Task Migration_SeedsTaskStatuses()
    {
        await using var db = _fixture.CreateContext();

        var names = db.TaskStatuses.OrderBy(s => s.Id).Select(s => s.Name).ToList();

        Assert.Equal(["Pending", "InProgress", "Done"], names);
    }
}
