using ChronosAtelier.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ChronosAtelier.Infrastructure.Persistence.Configurations;

public sealed class WatchConfiguration : IEntityTypeConfiguration<Watch>
{
    public void Configure(EntityTypeBuilder<Watch> builder)
    {
        builder.ToTable("Watches");
        builder.HasKey(watch => watch.Id);
        builder.Property(watch => watch.Name).HasMaxLength(160).IsRequired();
        builder.Property(watch => watch.Slug).HasMaxLength(160).IsRequired();
        builder.Property(watch => watch.Type).HasMaxLength(60).IsRequired();
        builder.Property(watch => watch.Currency).HasMaxLength(8).IsRequired();
        builder.Property(watch => watch.Price).HasPrecision(18, 2);
        builder.Property(watch => watch.ShortDescription).HasMaxLength(400).IsRequired();
        builder.Property(watch => watch.Description).HasMaxLength(1200).IsRequired();
        builder.Property(watch => watch.ImageUrl).HasMaxLength(500).IsRequired();
        builder.HasIndex(watch => watch.Slug).IsUnique();
        builder.HasIndex(watch => new { watch.BrandId, watch.Type });
        builder.HasOne(watch => watch.Brand)
            .WithMany(brand => brand.Watches)
            .HasForeignKey(watch => watch.BrandId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
