using ChronosAtelier.Domain.Common;

namespace ChronosAtelier.Domain.Entities;

public sealed class Image : Entity
{
    private Image()
    {
    }

    public Image(string fileName, string url, string? contentType, long sizeBytes, string originalFileName)
    {
        FileName = fileName;
        Url = url;
        ContentType = contentType;
        SizeBytes = sizeBytes;
        OriginalFileName = originalFileName;
    }

    public string FileName { get; private set; } = string.Empty;

    public string Url { get; private set; } = string.Empty;

    public string? ContentType { get; private set; }

    public long SizeBytes { get; private set; }

    public string OriginalFileName { get; private set; } = string.Empty;
}