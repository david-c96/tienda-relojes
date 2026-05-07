using ChronosAtelier.Application.Abstractions.Persistence;
using ChronosAtelier.Domain.Entities;
using ChronosAtelier.Infrastructure.Persistence;

namespace ChronosAtelier.Infrastructure.Persistence.Repositories;

public sealed class ImageRepository(ChronosAtelierDbContext context) : IImageRepository
{
    public async Task<Image> AddAsync(Image image, CancellationToken cancellationToken = default)
    {
        await context.Images.AddAsync(image, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return image;
    }
}