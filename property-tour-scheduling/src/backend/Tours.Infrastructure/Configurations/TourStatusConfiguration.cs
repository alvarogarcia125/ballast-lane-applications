using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tours.Domain.Tours;

namespace Tours.Infrastructure.Configurations;

internal sealed class TourStatusConfiguration : IEntityTypeConfiguration<TourStatusRow>
{
    public void Configure(EntityTypeBuilder<TourStatusRow> builder)
    {
        builder.ToTable("TourStatuses");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).HasConversion<byte>().HasColumnType("tinyint").ValueGeneratedNever();
        builder.Property(s => s.Name).HasMaxLength(30).IsRequired();
        builder.HasIndex(s => s.Name).IsUnique();

        builder.HasData(Enum.GetValues<TourStatus>().Select(s => new TourStatusRow
        {
            Id = s,
            Name = s.ToString(),
            IsFinal = s.IsFinal(),
        }));
    }
}
