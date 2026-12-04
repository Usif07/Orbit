using Orbit.SharedKernel;

namespace Orbit.Identity.Domain;

internal sealed class Merchant : Entity
{
    private Merchant() { }

    public Guid UserId { get; private set; }
    public string CommercialName { get; private set; } = default!;
    public DateTime CreatedAt { get; private set; }

    public static Merchant Create(Guid userId, string commercialName) => new()
    {
        UserId = userId,
        CommercialName = commercialName,
        CreatedAt = DateTime.UtcNow,
    };
}