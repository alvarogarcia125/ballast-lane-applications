using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tours.Domain.Helpers;
using Tours.Domain.Prospects;
using Tours.Domain.Users;

namespace Tours.Infrastructure.Configurations;

internal sealed class ProspectConfiguration : IEntityTypeConfiguration<Prospect>
{
    public void Configure(EntityTypeBuilder<Prospect> builder)
    {
        builder.ToTable("Prospects");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.FullName).HasMaxLength(Prospect.FullNameMaxLength).IsRequired();
        builder.Property(p => p.Email).HasMaxLength(EmailAddress.MaxLength).IsRequired();
        builder.Property(p => p.Phone).HasMaxLength(Prospect.PhoneMaxLength);
        builder.Property(p => p.CreatedAt).IsRequired();

        builder.HasOne<User>().WithMany().HasForeignKey(p => p.AgentId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(p => new { p.AgentId, p.Email }).IsUnique();
    }
}
