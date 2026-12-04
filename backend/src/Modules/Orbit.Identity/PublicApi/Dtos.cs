namespace Orbit.Identity.PublicApi;

public enum UserRole
{
    Merchant,
    Courier,
    WarehouseStaff,
    Manager,
    Admin
}

public sealed record UserDto(Guid Id, string Email, string FullName, UserRole Role);

public sealed record ZoneDto(Guid Id, string Name);

public sealed record MerchantAddressDto(
    Guid Id,
    Guid MerchantId,
    string BranchName,
    Guid ZoneId,
    string Address,
    decimal? Latitude,
    decimal? Longitude,
    string ContactPhone);