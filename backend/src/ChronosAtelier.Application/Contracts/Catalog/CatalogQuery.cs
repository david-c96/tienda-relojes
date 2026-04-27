namespace ChronosAtelier.Application.Contracts.Catalog;

public sealed class CatalogQuery
{
    public string? Search { get; init; }

    public string? Brand { get; init; }

    public string? Type { get; init; }

    public decimal? MaxPrice { get; init; }

    public string Sort { get; init; } = "featured";
}
