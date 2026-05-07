using ChronosAtelier.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ChronosAtelier.Infrastructure.Persistence.Configurations;

public sealed class ImageConfiguration : IEntityTypeConfiguration<Image>
{
    public void Configure(EntityTypeBuilder<Image> builder)
    {
        builder.ToTable("Images");
        builder.HasKey(image => image.Id);
        builder.Property(image => image.FileName).HasMaxLength(255).IsRequired();
        builder.Property(image => image.Url).HasMaxLength(500).IsRequired();
        builder.Property(image => image.ContentType).HasMaxLength(100);
        builder.Property(image => image.OriginalFileName).HasMaxLength(255).IsRequired();
    }
}