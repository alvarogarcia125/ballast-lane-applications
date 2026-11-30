using TaskManagement.Application.Tasks;
using TaskManagement.Domain.Tasks;

namespace TaskManagement.Application.Tests.Tasks;

public class TaskStatusParserTests
{
    [Theory]
    [InlineData("Pending", TaskItemStatus.Pending)]
    [InlineData("inprogress", TaskItemStatus.InProgress)]
    [InlineData(" DONE ", TaskItemStatus.Done)]
    public void TryParse_KnownNames_Succeeds(string value, TaskItemStatus expected)
    {
        Assert.True(TaskStatusParser.TryParse(value, out var status));
        Assert.Equal(expected, status);
    }

    [Theory]
    [InlineData("1")]
    [InlineData("7")]
    [InlineData("Pending,Done")]
    [InlineData("archived")]
    [InlineData(null)]
    public void TryParse_NumbersAndUnknownNames_Fail(string? value)
    {
        Assert.False(TaskStatusParser.TryParse(value, out _));
    }
}
