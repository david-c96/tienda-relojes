using ChronosAtelier.Domain.Common;

namespace ChronosAtelier.Domain.Entities;

public sealed class Brand : Entity
{
    private readonly List<Watch> _watches = [];

    private Brand()
    {
    }

    public Brand(string name, string slug, string? description = null)
    {
        Name = name;
        Slug = slug;
        Description = description;
    }

    public string Name { get; private set; } = string.Empty;

    public string Slug { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public IReadOnlyCollection<Watch> Watches => _watches;
}
