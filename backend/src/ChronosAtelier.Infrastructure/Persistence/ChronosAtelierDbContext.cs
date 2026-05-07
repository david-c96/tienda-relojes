using ChronosAtelier.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ChronosAtelier.Infrastructure.Persistence;

public sealed class ChronosAtelierDbContext(DbContextOptions<ChronosAtelierDbContext> options) : DbContext(options)
{
    public DbSet<Brand> Brands => Set<Brand>();

    public DbSet<Watch> Watches => Set<Watch>();

    public DbSet<Order> Orders => Set<Order>();

    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    public DbSet<Image> Images => Set<Image>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ChronosAtelierDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
