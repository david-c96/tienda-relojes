using ChronosAtelier.Application.Contracts.Catalog;
using ChronosAtelier.Domain.Entities;

namespace ChronosAtelier.Application.Abstractions.Persistence;

public interface IWatchRepository
{
    Task<IReadOnlyList<Watch>> GetFeaturedAsync(int count, CancellationToken cancellationToken);

    Task<IReadOnlyList<Watch>> SearchAsync(CatalogQuery query, CancellationToken cancellationToken);

    Task<Watch?> GetBySlugAsync(string slug, CancellationToken cancellationToken);

    Task<IReadOnlyList<Watch>> GetRelatedByTypeAsync(string type, string currentSlug, int count, CancellationToken cancellationToken);

    Task<IReadOnlyList<Brand>> GetBrandsAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<Watch>> GetByIdsAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken);
}
