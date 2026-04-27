namespace ChronosAtelier.Application.Contracts.Catalog;

public sealed record BrandDto(Guid Id, string Name, string Slug, string? Description);
