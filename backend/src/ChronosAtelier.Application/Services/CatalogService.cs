using ChronosAtelier.Application.Abstractions.Persistence;
using ChronosAtelier.Application.Abstractions.Services;
using ChronosAtelier.Application.Contracts.Catalog;

namespace ChronosAtelier.Application.Services;

public sealed class CatalogService(IWatchRepository watchRepository) : ICatalogService
{
    public async Task<CatalogHomeDto> GetHomeAsync(CancellationToken cancellationToken)
    {
        var featured = await watchRepository.GetFeaturedAsync(4, cancellationToken);
        var brands = await watchRepository.GetBrandsAsync(cancellationToken);
        var allWatches = await watchRepository.SearchAsync(new CatalogQuery(), cancellationToken);

        return new CatalogHomeDto(
            featured.Select(MapCatalogItem).ToList(),
            brands.Select(brand => new BrandDto(brand.Id, brand.Name, brand.Slug, brand.Description)).ToList(),
            allWatches.Count);
    }

    public async Task<IReadOnlyList<CatalogItemDto>> SearchAsync(CatalogQuery query, CancellationToken cancellationToken)
    {
        var watches = await watchRepository.SearchAsync(query, cancellationToken);
        return watches.Select(MapCatalogItem).ToList();
    }

    public async Task<WatchDetailDto?> GetBySlugAsync(string slug, CancellationToken cancellationToken)
    {
        var watch = await watchRepository.GetBySlugAsync(slug, cancellationToken);

        if (watch is null)
        {
            return null;
        }

        var related = await watchRepository.GetRelatedByTypeAsync(watch.Type, watch.Slug, 3, cancellationToken);

        return new WatchDetailDto(
            watch.Id,
            watch.Name,
            watch.Slug,
            watch.Brand.Name,
            watch.Type,
            watch.Price,
            watch.Currency,
            watch.StockQuantity,
            watch.ShortDescription,
            watch.Description,
            watch.IsFeatured,
            watch.PopularityScore,
            watch.ImageUrl,
            related.Select(MapCatalogItem).ToList());
    }

    public async Task<IReadOnlyList<BrandDto>> GetBrandsAsync(CancellationToken cancellationToken)
    {
        var brands = await watchRepository.GetBrandsAsync(cancellationToken);
        return brands.Select(brand => new BrandDto(brand.Id, brand.Name, brand.Slug, brand.Description)).ToList();
    }

    private static CatalogItemDto MapCatalogItem(Domain.Entities.Watch watch) =>
        new(
            watch.Id,
            watch.Name,
            watch.Slug,
            watch.Brand.Name,
            watch.Type,
            watch.Price,
            watch.Currency,
            watch.StockQuantity,
            watch.ShortDescription,
            watch.IsFeatured,
            watch.PopularityScore,
            watch.ImageUrl);
}
