using ChronosAtelier.Domain.Common;

namespace ChronosAtelier.Domain.Entities;

public sealed class Watch : Entity
{
    private Watch()
    {
    }

    public Watch(
        Guid brandId,
        string name,
        string slug,
        string type,
        decimal price,
        string currency,
        int stockQuantity,
        string shortDescription,
        string description,
        bool isFeatured,
        int popularityScore,
        string imageUrl)
    {
        BrandId = brandId;
        Name = name;
        Slug = slug;
        Type = type;
        Price = price;
        Currency = currency;
        StockQuantity = stockQuantity;
        ShortDescription = shortDescription;
        Description = description;
        IsFeatured = isFeatured;
        PopularityScore = popularityScore;
        ImageUrl = imageUrl;
    }

    public Guid BrandId { get; private set; }

    public Brand Brand { get; private set; } = null!;

    public string Name { get; private set; } = string.Empty;

    public string Slug { get; private set; } = string.Empty;

    public string Type { get; private set; } = string.Empty;

    public decimal Price { get; private set; }

    public string Currency { get; private set; } = "USD";

    public int StockQuantity { get; private set; }

    public string ShortDescription { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;

    public bool IsFeatured { get; private set; }

    public int PopularityScore { get; private set; }

    public string ImageUrl { get; private set; } = string.Empty;
}
