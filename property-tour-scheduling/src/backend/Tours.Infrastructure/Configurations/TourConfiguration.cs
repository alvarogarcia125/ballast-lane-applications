using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tours.Domain.Tours;
using Tours.Domain.Users;

namespace Tours.Infrastructure.Configurations;

internal sealed class TourConfiguration : IEntityTypeConfiguration<Tour>
{
    /// <summary>Name of the index that prevents double booking; used to translate the SQL error.</summary>
    public const string SlotIndexName = "IX_Tours_PropertyId_ScheduledAt";

    public void Configure(EntityTypeBuilder<Tour> builder)
    {
        builder.ToTable("Tours");
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Status)
            .HasColumnName("StatusId")
            .HasConversion<byte>()
            .HasColumnType("tinyint");
        builder.HasOne<TourStatusRow>().WithMany().HasForeignKey(t => t.Status).OnDelete(DeleteBehavior.Restrict);

        builder.Property(t => t.ScheduledAt).IsRequired();
        builder.Property(t => t.Notes).HasMaxLength(Tour.NotesMaxLength);
        builder.Property(t => t.CreatedAt).IsRequired();
        builder.Property(t => t.UpdatedAt).IsRequired();

        // Restrict everywhere: SQL Server rejects multiple cascade paths (Users -> Prospects -> Tours and Users -> Tours).
        builder.HasOne<User>().WithMany().HasForeignKey(t => t.AgentId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(t => t.Property).WithMany().HasForeignKey(t => t.PropertyId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(t => t.Prospect).WithMany().HasForeignKey(t => t.ProspectId).OnDelete(DeleteBehavior.Restrict);

        // One live tour per property per hour. Cancelled tours free the slot.
        builder.HasIndex(t => new { t.PropertyId, t.ScheduledAt })
            .IsUnique()
            .HasFilter($"[StatusId] <> {(byte)TourStatus.Cancelled}")
            .HasDatabaseName(SlotIndexName);

        builder.HasIndex(t => new { t.AgentId, t.ScheduledAt });
    }
}
