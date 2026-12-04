using Orbit.SharedKernel;

namespace Orbit.Identity.Domain;

internal sealed class Courier : Entity
{
    private Courier() { }

    public Guid UserId { get; private set; }
    public string BadgeNumber { get; private set; } = default!;
    public string Phone { get; private set; } = default!;
    public bool IsActive { get; private set; } = true;
    public DateTime CreatedAt { get; private set; }

    public static Courier Create(Guid userId, string badgeNumber, string phone) => new()
    {
        UserId = userId,
        BadgeNumber = badgeNumber,
        Phone = phone,
        IsActive = true,
        CreatedAt = DateTime.UtcNow,
    };

    public void Deactivate() => IsActive = false;
    public void Reactivate() => IsActive = true;
}