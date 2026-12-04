using Microsoft.EntityFrameworkCore;
using Orbit.Identity.Domain;

namespace Orbit.Identity.Infrastructure;

internal sealed class IdentityDbContext(DbContextOptions<IdentityDbContext> options) : DbContext(options)
{
    public const string Schema = "identity";

    public DbSet<ApplicationUser> Users => Set<ApplicationUser>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<Merchant> Merchants => Set<Merchant>();
    public DbSet<MerchantAddress> MerchantAddresses => Set<MerchantAddress>();
    public DbSet<Courier> Couriers => Set<Courier>();
    public DbSet<WarehouseStaff> WarehouseStaff => Set<WarehouseStaff>();
    public DbSet<DeviceToken> DeviceTokens => Set<DeviceToken>();
    public DbSet<Zone> Zones => Set<Zone>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(IdentityDbContext).Assembly);
    }
}