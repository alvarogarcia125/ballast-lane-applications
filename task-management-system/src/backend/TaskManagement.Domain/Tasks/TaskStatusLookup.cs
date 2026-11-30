namespace TaskManagement.Domain.Tasks;

/// <summary>Row of the TaskStatuses lookup table. The code uses <see cref="TaskItemStatus"/>.</summary>
public class TaskStatusLookup
{
    public TaskStatusLookup(TaskItemStatus id, string name)
    {
        Id = id;
        Name = name;
    }

    public TaskItemStatus Id { get; private set; }

    public string Name { get; private set; }
}
