using ChronosAtelier.Application.Abstractions.Persistence;
using ChronosAtelier.Application.Contracts.Catalog;
using ChronosAtelier.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ChronosAtelier.Infrastructure.Persistence.Repositories;

public sealed class WatchRepository(ChronosAtelierDbContext dbContext) : IWatchRepository
{
    public async Task<IReadOnlyList<Watch>> GetFeaturedAsync(int count, CancellationToken cancellationToken) =>
        await dbContext.Watches.AsNoTracking()
            .Include(watch => watch.Brand)
            .Where(watch => watch.IsFeatured)
            .OrderByDescending(watch => watch.PopularityScore)
            .Take(count)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Watch>> SearchAsync(CatalogQuery query, CancellationToken cancellationToken)
    {
        var watchesQuery = dbContext.Watches.AsNoTracking().Include(watch => watch.Brand).AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = query.Search.Trim().ToLower();
            watchesQuery = watchesQuery.Where(watch =>
                watch.Name.ToLower().Contains(search) ||
                watch.Brand.Name.ToLower().Contains(search) ||
                watch.Type.ToLower().Contains(search));
        }

        if (!string.IsNullOrWhiteSpace(query.Brand))
        {
            var brand = query.Brand.Trim().ToLower();
            watchesQuery = watchesQuery.Where(watch =>
                watch.Brand.Slug.ToLower() == brand || watch.Brand.Name.ToLower() == brand);
        }

        if (!string.IsNullOrWhiteSpace(query.Type))
        {
            var type = query.Type.Trim().ToLower();
            watchesQuery = watchesQuery.Where(watch => watch.Type.ToLower() == type);
        }

        if (query.MaxPrice.HasValue)
        {
            watchesQuery = watchesQuery.Where(watch => watch.Price <= query.MaxPrice.Value);
        }

        watchesQuery = query.Sort.Trim().ToLowerInvariant() switch
        {
            "price-asc" => watchesQuery.OrderBy(watch => watch.Price),
            "price-desc" => watchesQuery.OrderByDescending(watch => watch.Price),
            "popular" => watchesQuery.OrderByDescending(watch => watch.PopularityScore),
            _ => watchesQuery.OrderByDescending(watch => watch.IsFeatured).ThenByDescending(watch => watch.PopularityScore)
        };

        return await watchesQuery.ToListAsync(cancellationToken);
    }

    public async Task<Watch?> GetBySlugAsync(string slug, CancellationToken cancellationToken) =>
        await dbContext.Watches.AsNoTracking()
            .Include(watch => watch.Brand)
            .FirstOrDefaultAsync(watch => watch.Slug == slug, cancellationToken);

    public async Task<IReadOnlyList<Watch>> GetRelatedByTypeAsync(string type, string currentSlug, int count, CancellationToken cancellationToken) =>
        await dbContext.Watches.AsNoTracking()
            .Include(watch => watch.Brand)
            .Where(watch => watch.Type == type && watch.Slug != currentSlug)
            .OrderByDescending(watch => watch.PopularityScore)
            .Take(count)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Brand>> GetBrandsAsync(CancellationToken cancellationToken) =>
        await dbContext.Brands.AsNoTracking().OrderBy(brand => brand.Name).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Watch>> GetByIdsAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken)
    {
        var idSet = ids.ToHashSet();
        return await dbContext.Watches.Where(watch => idSet.Contains(watch.Id)).ToListAsync(cancellationToken);
    }
}
