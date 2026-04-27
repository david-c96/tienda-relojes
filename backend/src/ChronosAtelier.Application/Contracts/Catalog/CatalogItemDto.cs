namespace ChronosAtelier.Application.Contracts.Catalog;

public sealed record CatalogItemDto(
    Guid Id,
    string Name,
    string Slug,
    string Brand,
    string Type,
    decimal Price,
    string Currency,
    int StockQuantity,
    string ShortDescription,
    bool IsFeatured,
    int PopularityScore,
    string ImageUrl);
