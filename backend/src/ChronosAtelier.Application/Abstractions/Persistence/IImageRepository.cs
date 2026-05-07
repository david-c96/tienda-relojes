using ChronosAtelier.Domain.Entities;

namespace ChronosAtelier.Application.Abstractions.Persistence;

public interface IImageRepository
{
    Task<Image> AddAsync(Image image, CancellationToken cancellationToken = default);
}