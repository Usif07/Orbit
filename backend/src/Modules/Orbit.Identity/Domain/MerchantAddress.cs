using Orbit.SharedKernel;

namespace Orbit.Identity.Domain;

internal sealed class MerchantAddress : Entity
{
    private MerchantAddress() { }

    public Guid MerchantId { get; private set; }
    public Guid ZoneId { get; private set; }
    public string BranchName { get; private set; } = default!;
    public string Address { get; private set; } = default!;
    public decimal? Latitude { get; private set; }
    public decimal? Longitude { get; private set; }
    public string ContactPhone { get; private set; } = default!;
    public bool IsDefault { get; private set; }
    public bool IsActive { get; private set; } = true;
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    public static MerchantAddress Create(
        Guid merchantId, Guid zoneId, string branchName, string address,
        string contactPhone, bool isDefault, decimal? latitude = null, decimal? longitude = null)
    {
        var now = DateTime.UtcNow;
        return new MerchantAddress
        {
            MerchantId = merchantId,
            ZoneId = zoneId,
            BranchName = branchName,
            Address = address,
            ContactPhone = contactPhone,
            IsDefault = isDefault,
            Latitude = latitude,
            Longitude = longitude,
            IsActive = true,
            CreatedAt = now,
            UpdatedAt = now,
        };
    }

    public void MakeDefault() { IsDefault = true; UpdatedAt = DateTime.UtcNow; }
    public void ClearDefault() { IsDefault = false; UpdatedAt = DateTime.UtcNow; }
    public void Deactivate() { IsActive = false; UpdatedAt = DateTime.UtcNow; }
}