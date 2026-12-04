using Orbit.SharedKernel;

namespace Orbit.Identity.Domain;

internal sealed class Zone : Entity
{
    private Zone() { }

    public string Name { get; private set; } = default!;
    public bool IsActive { get; private set; } = true;
    public DateTime CreatedAt { get; private set; }

    public static Zone Create(string name) => new()
    {
        Name = name,
        IsActive = true,
        CreatedAt = DateTime.UtcNow,
    };
}