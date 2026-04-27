using ChronosAtelier.Application.Abstractions.Persistence;
using ChronosAtelier.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ChronosAtelier.Infrastructure.Persistence.Repositories;

public sealed class OrderRepository(ChronosAtelierDbContext dbContext) : IOrderRepository
{
    public async Task AddAsync(Order order, CancellationToken cancellationToken) =>
        await dbContext.Orders.AddAsync(order, cancellationToken);

    public async Task<Order?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        await dbContext.Orders.AsNoTracking()
            .Include(order => order.Items)
            .FirstOrDefaultAsync(order => order.Id == id, cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken) =>
        dbContext.SaveChangesAsync(cancellationToken);
}
