using ChronosAtelier.Application.Abstractions.Persistence;
using ChronosAtelier.Application.Abstractions.Services;
using ChronosAtelier.Application.Contracts.Uploads;
using ChronosAtelier.Domain.Entities;
using Microsoft.Extensions.Hosting;

namespace ChronosAtelier.Infrastructure.Storage;

public sealed class LocalFileStorageService(IHostEnvironment environment, IImageRepository imageRepository) : IFileStorageService
{
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".webp"
    };

    private const long MaxBytes = 5 * 1024 * 1024;

    public async Task<StoredFileDto> SaveProductImageAsync(Stream fileStream, string originalFileName, string? contentType, CancellationToken cancellationToken)
    {
        var extension = Path.GetExtension(originalFileName);

        if (string.IsNullOrWhiteSpace(extension) || !AllowedExtensions.Contains(extension))
        {
            throw new InvalidOperationException("Only .jpg, .jpeg, .png and .webp files are allowed.");
        }

        var uploadsRoot = Path.Combine(environment.ContentRootPath, "wwwroot", "uploads");
        Directory.CreateDirectory(uploadsRoot);

        var safeName = Path.GetFileNameWithoutExtension(originalFileName);
        safeName = string.Concat(safeName.Select(ch => char.IsLetterOrDigit(ch) ? char.ToLowerInvariant(ch) : '-')).Trim('-');
        safeName = string.IsNullOrWhiteSpace(safeName) ? "watch" : safeName;

        var fileName = $"{safeName}-{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
        var fullPath = Path.Combine(uploadsRoot, fileName);

        await using var output = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        await fileStream.CopyToAsync(output, cancellationToken);

        if (output.Length > MaxBytes)
        {
            output.Close();
            File.Delete(fullPath);
            throw new InvalidOperationException("The file exceeds the 5 MB limit.");
        }

        var storedFile = new StoredFileDto(fileName, $"/uploads/{fileName}", contentType ?? "application/octet-stream", output.Length);

        // Save to database
        var image = new Image(fileName, storedFile.Url, storedFile.ContentType, storedFile.SizeInBytes, originalFileName);
        await imageRepository.AddAsync(image, cancellationToken);

        return storedFile;
    }
}
