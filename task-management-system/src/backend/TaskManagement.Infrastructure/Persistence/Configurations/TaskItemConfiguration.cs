using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskManagement.Domain.Tasks;
using TaskManagement.Domain.Users;

namespace TaskManagement.Infrastructure.Persistence.Configurations;

internal sealed class TaskItemConfiguration : IEntityTypeConfiguration<TaskItem>
{
    public void Configure(EntityTypeBuilder<TaskItem> builder)
    {
        builder.ToTable("Tasks");
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Title).HasMaxLength(TaskItemRules.TitleMaxLength).IsRequired();
        builder.Property(t => t.Description).HasMaxLength(TaskItemRules.DescriptionMaxLength);
        builder.Property(t => t.Status).HasColumnName("StatusId").HasConversion<byte>();
        builder.Property(t => t.DueDate).HasColumnType("date");
        builder.Property(t => t.CreatedAt).HasColumnType("datetime2");
        builder.Property(t => t.UpdatedAt).HasColumnType("datetime2");
        builder.Property(t => t.RowVersion).IsRowVersion();

        builder.HasOne<User>().WithMany().HasForeignKey(t => t.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<TaskStatusLookup>().WithMany().HasForeignKey(t => t.Status).OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(t => new { t.UserId, t.Status, t.DueDate });
    }
}
