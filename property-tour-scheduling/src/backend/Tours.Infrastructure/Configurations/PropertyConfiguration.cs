using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tours.Domain.Properties;

namespace Tours.Infrastructure.Configurations;

internal sealed class PropertyConfiguration : IEntityTypeConfiguration<Property>
{
    public void Configure(EntityTypeBuilder<Property> builder)
    {
        builder.ToTable("Properties");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Name).HasMaxLength(150).IsRequired();
        builder.Property(p => p.Address).HasMaxLength(250).IsRequired();
        builder.Property(p => p.IsActive).IsRequired();

        builder.HasData(
            new Property(1, "Riverside Lofts", "120 River St, Austin, TX"),
            new Property(2, "Maple Court Apartments", "45 Maple Ave, Denver, CO"),
            new Property(3, "Harbor View Residences", "8 Harbor Blvd, San Diego, CA"),
            new Property(4, "Oakwood Townhomes", "310 Oak Ln, Raleigh, NC"),
            new Property(5, "The Summit at Pine Ridge", "77 Ridge Rd, Boise, ID"),
            new Property(6, "Cedar Park Flats (closed for renovation)", "19 Cedar Park, Columbus, OH", isActive: false));
    }
}
