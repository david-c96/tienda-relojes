namespace ChronosAtelier.Application.Contracts.Catalog;

public sealed record WatchDetailDto(
    Guid Id,
    string Name,
    string Slug,
    string Brand,
    string Type,
    decimal Price,
    string Currency,
    int StockQuantity,
    string ShortDescription,
    string Description,
    bool IsFeatured,
    int PopularityScore,
    string ImageUrl,
    IReadOnlyList<CatalogItemDto> RelatedWatches);
