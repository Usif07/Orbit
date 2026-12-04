using Microsoft.EntityFrameworkCore;
using Orbit.Identity.Infrastructure;
using Orbit.Identity.PublicApi;

namespace Orbit.Identity;

internal sealed class IdentityApi(IdentityDbContext db) : IIdentityApi
{
	public Task<UserDto?> GetUserAsync(Guid userId, CancellationToken cancellationToken = default) =>
		db.Users.Where(u => u.Id == userId)
			.Select(u => new UserDto(u.Id, u.Email, u.FullName, u.Role))
			.FirstOrDefaultAsync(cancellationToken);

	public async Task<IReadOnlyList<ZoneDto>> GetZonesAsync(CancellationToken cancellationToken = default) =>
		await db.Zones.Where(z => z.IsActive).OrderBy(z => z.Name)
			.Select(z => new ZoneDto(z.Id, z.Name))
			.ToListAsync(cancellationToken);

	public Task<MerchantAddressDto?> GetMerchantDefaultAddressAsync(Guid merchantId, CancellationToken cancellationToken = default) =>
		db.MerchantAddresses
			.Where(a => a.MerchantId == merchantId && a.IsDefault && a.IsActive)
			.Select(a => new MerchantAddressDto(
				a.Id, a.MerchantId, a.BranchName, a.ZoneId, a.Address, a.Latitude, a.Longitude, a.ContactPhone))
			.FirstOrDefaultAsync(cancellationToken);
}