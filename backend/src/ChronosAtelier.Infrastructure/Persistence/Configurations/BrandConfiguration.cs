using ChronosAtelier.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ChronosAtelier.Infrastructure.Persistence.Configurations;

public sealed class BrandConfiguration : IEntityTypeConfiguration<Brand>
{
    public void Configure(EntityTypeBuilder<Brand> builder)
    {
        builder.ToTable("Brands");
        builder.HasKey(brand => brand.Id);
        builder.Property(brand => brand.Name).HasMaxLength(120).IsRequired();
        builder.Property(brand => brand.Slug).HasMaxLength(120).IsRequired();
        builder.Property(brand => brand.Description).HasMaxLength(500);
        builder.HasIndex(brand => brand.Slug).IsUnique();
    }
}
