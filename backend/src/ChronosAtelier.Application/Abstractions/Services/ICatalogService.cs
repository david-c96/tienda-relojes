using ChronosAtelier.Application.Contracts.Catalog;

namespace ChronosAtelier.Application.Abstractions.Services;

public interface ICatalogService
{
    Task<CatalogHomeDto> GetHomeAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<CatalogItemDto>> SearchAsync(CatalogQuery query, CancellationToken cancellationToken);

    Task<WatchDetailDto?> GetBySlugAsync(string slug, CancellationToken cancellationToken);

    Task<IReadOnlyList<BrandDto>> GetBrandsAsync(CancellationToken cancellationToken);
}
