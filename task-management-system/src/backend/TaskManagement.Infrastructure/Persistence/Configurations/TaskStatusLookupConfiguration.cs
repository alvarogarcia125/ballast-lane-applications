using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskManagement.Domain.Tasks;

namespace TaskManagement.Infrastructure.Persistence.Configurations;

internal sealed class TaskStatusLookupConfiguration : IEntityTypeConfiguration<TaskStatusLookup>
{
    public void Configure(EntityTypeBuilder<TaskStatusLookup> builder)
    {
        builder.ToTable("TaskStatuses");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).HasConversion<byte>().ValueGeneratedNever();
        builder.Property(s => s.Name).HasMaxLength(50).IsRequired();
        builder.HasIndex(s => s.Name).IsUnique();

        builder.HasData(
            new TaskStatusLookup(TaskItemStatus.Pending, nameof(TaskItemStatus.Pending)),
            new TaskStatusLookup(TaskItemStatus.InProgress, nameof(TaskItemStatus.InProgress)),
            new TaskStatusLookup(TaskItemStatus.Done, nameof(TaskItemStatus.Done)));
    }
}
