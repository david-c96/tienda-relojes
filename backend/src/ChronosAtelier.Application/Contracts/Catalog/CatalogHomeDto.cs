namespace ChronosAtelier.Application.Contracts.Catalog;

public sealed record CatalogHomeDto(
    IReadOnlyList<CatalogItemDto> FeaturedWatches,
    IReadOnlyList<BrandDto> Brands,
    int TotalReferences);
