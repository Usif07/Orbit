namespace Orbit.Identity.PublicApi;

public interface IIdentityApi
{
    Task<UserDto?> GetUserAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ZoneDto>> GetZonesAsync(CancellationToken cancellationToken = default);

    Task<MerchantAddressDto?> GetMerchantDefaultAddressAsync(Guid merchantId, CancellationToken cancellationToken = default);
}