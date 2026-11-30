using TaskManagement.Domain.Common;
using TaskManagement.Domain.Tasks;

namespace TaskManagement.Domain.Tests;

public class TaskItemTests
{
    private static readonly DateOnly Today = new(2026, 11, 30);
    private static readonly DateTime Now = new(2026, 11, 30, 15, 0, 0, DateTimeKind.Utc);

    private static TaskItem NewTask(DateOnly? dueDate = null) => new(1, "Write tests", "first", dueDate, Today, Now);

    [Fact]
    public void Constructor_ValidData_StartsPendingWithTimestamps()
    {
        var task = NewTask(Today);

        Assert.Equal(TaskItemStatus.Pending, task.Status);
        Assert.Equal(Now, task.CreatedAt);
        Assert.Equal(Now, task.UpdatedAt);
        Assert.Equal(Today, task.DueDate);
    }

    [Fact]
    public void Constructor_TitleWithSpaces_IsTrimmed()
    {
        var task = new TaskItem(1, "  Buy milk  ", null, null, Today, Now);

        Assert.Equal("Buy milk", task.Title);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_BlankTitle_Throws(string title)
    {
        Assert.Throws<DomainException>(() => new TaskItem(1, title, null, null, Today, Now));
    }

    [Fact]
    public void Constructor_TitleAtMaxLength_IsAccepted()
    {
        var task = new TaskItem(1, new string('a', TaskItemRules.TitleMaxLength), null, null, Today, Now);

        Assert.Equal(TaskItemRules.TitleMaxLength, task.Title.Length);
    }

    [Fact]
    public void Constructor_TitleOverMaxLength_Throws()
    {
        Assert.Throws<DomainException>(() => new TaskItem(1, new string('a', TaskItemRules.TitleMaxLength + 1), null, null, Today, Now));
    }

    [Fact]
    public void Constructor_DescriptionOverMaxLength_Throws()
    {
        Assert.Throws<DomainException>(() => new TaskItem(1, "t", new string('d', TaskItemRules.DescriptionMaxLength + 1), null, Today, Now));
    }

    [Fact]
    public void Constructor_BlankDescription_IsStoredAsNull()
    {
        var task = new TaskItem(1, "t", "   ", null, Today, Now);

        Assert.Null(task.Description);
    }

    [Fact]
    public void Constructor_DueDateYesterday_Throws()
    {
        Assert.Throws<DomainException>(() => NewTask(Today.AddDays(-1)));
    }

    [Fact]
    public void Constructor_NoUser_Throws()
    {
        Assert.Throws<DomainException>(() => new TaskItem(0, "t", null, null, Today, Now));
    }

    [Fact]
    public void Update_PastDueDateUnchanged_IsAllowed()
    {
        var task = NewTask(Today);
        var later = Today.AddDays(5);

        task.Update("New title", null, Today, TaskItemStatus.InProgress, later, Now.AddDays(5));

        Assert.Equal("New title", task.Title);
        Assert.Equal(Today, task.DueDate);
        Assert.Equal(TaskItemStatus.InProgress, task.Status);
    }

    [Fact]
    public void Update_ChangingDueDateToPast_Throws()
    {
        var task = NewTask(Today.AddDays(3));

        Assert.Throws<DomainException>(() => task.Update("t", null, Today.AddDays(-1), TaskItemStatus.Pending, Today, Now));
    }

    [Fact]
    public void Update_SetsUpdatedAt()
    {
        var task = NewTask();
        var later = Now.AddHours(1);

        task.Update("t", null, null, TaskItemStatus.Done, Today, later);

        Assert.Equal(later, task.UpdatedAt);
        Assert.Equal(Now, task.CreatedAt);
    }

    [Fact]
    public void ChangeStatus_UndefinedValue_Throws()
    {
        var task = NewTask();

        Assert.Throws<DomainException>(() => task.ChangeStatus((TaskItemStatus)7, Now));
    }

    [Fact]
    public void IsOwnedBy_OtherUser_ReturnsFalse()
    {
        var task = NewTask();

        Assert.True(task.IsOwnedBy(1));
        Assert.False(task.IsOwnedBy(2));
    }
}
