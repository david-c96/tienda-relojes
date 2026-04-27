using ChronosAtelier.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ChronosAtelier.Infrastructure.Persistence.Configurations;

public sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("Orders");
        builder.HasKey(order => order.Id);
        builder.Property(order => order.CustomerName).HasMaxLength(180).IsRequired();
        builder.Property(order => order.Email).HasMaxLength(180).IsRequired();
        builder.Property(order => order.Phone).HasMaxLength(40).IsRequired();
        builder.Property(order => order.City).HasMaxLength(120).IsRequired();
        builder.Property(order => order.Address).HasMaxLength(240).IsRequired();
        builder.Property(order => order.Currency).HasMaxLength(8).IsRequired();
        builder.Property(order => order.Subtotal).HasPrecision(18, 2);
        builder.Property(order => order.TaxAmount).HasPrecision(18, 2);
        builder.Property(order => order.ShippingAmount).HasPrecision(18, 2);
        builder.Property(order => order.TotalAmount).HasPrecision(18, 2);
        builder.HasMany(order => order.Items)
            .WithOne(item => item.Order)
            .HasForeignKey(item => item.OrderId);
    }
}
