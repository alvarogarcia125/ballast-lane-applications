using FluentValidation;
using NSubstitute;
using TaskManagement.Application.Abstractions;
using TaskManagement.Application.Common;
using TaskManagement.Application.Tasks;
using TaskManagement.Domain.Tasks;

namespace TaskManagement.Application.Tests.Tasks;

public class TaskServiceTests
{
    private const int Owner = 1;
    private const int OtherUser = 2;
    private static readonly DateTime Now = new(2026, 11, 30, 15, 0, 0, DateTimeKind.Utc);

    private readonly ITaskRepository _repository = Substitute.For<ITaskRepository>();
    private readonly FixedClock _clock = new(Now);
    private readonly TaskService _service;

    public TaskServiceTests()
    {
        _service = new TaskService(
            _repository,
            _clock,
            new CreateTaskRequestValidator(_clock),
            new UpdateTaskRequestValidator(),
            new ChangeTaskStatusRequestValidator(),
            new ListTasksRequestValidator());
    }

    private TaskItem OwnedTask() => new(Owner, "Existing", null, null, _clock.TodayUtc, Now);

    [Fact]
    public async Task CreateAsync_ValidRequest_AddsTaskForCaller()
    {
        var response = await _service.CreateAsync(Owner, new CreateTaskRequest("Write report", null, _clock.TodayUtc), CancellationToken.None);

        _repository.Received(1).Add(Arg.Is<TaskItem>(t => t.UserId == Owner && t.Title == "Write report"));
        await _repository.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        Assert.Equal("Pending", response.Status);
    }

    [Fact]
    public async Task CreateAsync_PastDueDate_ThrowsValidation()
    {
        var request = new CreateTaskRequest("Late", null, _clock.TodayUtc.AddDays(-1));

        await Assert.ThrowsAsync<ValidationException>(() => _service.CreateAsync(Owner, request, CancellationToken.None));
        _repository.DidNotReceive().Add(Arg.Any<TaskItem>());
    }

    [Fact]
    public async Task GetAsync_TaskOfAnotherUser_ThrowsNotFound()
    {
        _repository.GetForUserAsync(10, OtherUser, Arg.Any<CancellationToken>()).Returns((TaskItem?)null);

        await Assert.ThrowsAsync<NotFoundException>(() => _service.GetAsync(OtherUser, 10, CancellationToken.None));
    }

    [Fact]
    public async Task UpdateAsync_OwnedTask_AppliesChangesAndRowVersion()
    {
        var task = OwnedTask();
        _repository.GetForUserAsync(10, Owner, Arg.Any<CancellationToken>()).Returns(task);
        var rowVersion = Convert.ToBase64String([1, 2, 3, 4, 5, 6, 7, 8]);

        var response = await _service.UpdateAsync(Owner, 10, new UpdateTaskRequest("Renamed", "d", "done", null, rowVersion), CancellationToken.None);

        Assert.Equal("Renamed", response.Title);
        Assert.Equal("Done", response.Status);
        _repository.Received(1).SetExpectedRowVersion(task, Arg.Is<byte[]>(b => b.Length == 8));
    }

    [Fact]
    public async Task UpdateAsync_TaskOfAnotherUser_ThrowsNotFound()
    {
        var request = new UpdateTaskRequest("x", null, "Pending", null, Convert.ToBase64String([1]));

        await Assert.ThrowsAsync<NotFoundException>(() => _service.UpdateAsync(OtherUser, 10, request, CancellationToken.None));
        await _repository.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task UpdateAsync_StaleRowVersion_PropagatesConflict()
    {
        _repository.GetForUserAsync(10, Owner, Arg.Any<CancellationToken>()).Returns(OwnedTask());
        _repository.SaveChangesAsync(Arg.Any<CancellationToken>()).Returns(Task.FromException(new ConcurrencyConflictException("stale")));
        var request = new UpdateTaskRequest("x", null, "Pending", null, Convert.ToBase64String([1]));

        await Assert.ThrowsAsync<ConcurrencyConflictException>(() => _service.UpdateAsync(Owner, 10, request, CancellationToken.None));
    }

    [Theory]
    [InlineData("3")]
    [InlineData("7")]
    [InlineData("archived")]
    [InlineData("")]
    public async Task ChangeStatusAsync_InvalidStatus_ThrowsValidation(string status)
    {
        await Assert.ThrowsAsync<ValidationException>(() =>
            _service.ChangeStatusAsync(Owner, 10, new ChangeTaskStatusRequest(status), CancellationToken.None));
    }

    [Fact]
    public async Task DeleteAsync_TaskOfAnotherUser_ThrowsNotFoundAndRemovesNothing()
    {
        await Assert.ThrowsAsync<NotFoundException>(() => _service.DeleteAsync(OtherUser, 10, CancellationToken.None));
        _repository.DidNotReceive().Remove(Arg.Any<TaskItem>());
    }

    [Theory]
    [InlineData(0, 20)]
    [InlineData(1, 0)]
    [InlineData(1, 101)]
    public async Task ListAsync_InvalidPaging_ThrowsValidation(int page, int pageSize)
    {
        await Assert.ThrowsAsync<ValidationException>(() =>
            _service.ListAsync(Owner, new ListTasksRequest(null, null, page, pageSize), CancellationToken.None));
    }

    [Fact]
    public async Task ListAsync_StatusFilter_IsPassedToRepository()
    {
        _repository.ListForUserAsync(Owner, Arg.Any<TaskQuery>(), Arg.Any<CancellationToken>())
            .Returns(new PagedResult<TaskItem>([], 1, 20, 0));

        await _service.ListAsync(Owner, new ListTasksRequest("inprogress", null), CancellationToken.None);

        await _repository.Received(1).ListForUserAsync(
            Owner, Arg.Is<TaskQuery>(q => q.Status == TaskItemStatus.InProgress), Arg.Any<CancellationToken>());
    }
}
