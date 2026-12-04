using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Orbit.Identity.Domain;

namespace Orbit.Identity.Infrastructure;

internal sealed class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> b)
    {
        b.ToTable("ApplicationUser");
        b.HasKey(x => x.Id);
        b.Property(x => x.Email).HasMaxLength(256).IsRequired();
        b.HasIndex(x => x.Email).IsUnique();
        b.Property(x => x.PasswordHash).HasMaxLength(512).IsRequired();
        b.Property(x => x.FullName).HasMaxLength(200).IsRequired();
        b.Property(x => x.Role).HasConversion<string>().HasMaxLength(32).IsRequired();
    }
}

internal sealed class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> b)
    {
        b.ToTable("RefreshToken");
        b.HasKey(x => x.Id);
        b.Property(x => x.TokenHash).HasMaxLength(128).IsRequired();
        b.HasIndex(x => x.TokenHash).IsUnique();
        b.Ignore(x => x.IsActive);
        b.HasOne<ApplicationUser>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class MerchantConfiguration : IEntityTypeConfiguration<Merchant>
{
    public void Configure(EntityTypeBuilder<Merchant> b)
    {
        b.ToTable("Merchant");
        b.HasKey(x => x.Id);
        b.Property(x => x.CommercialName).HasMaxLength(200).IsRequired();
        b.HasIndex(x => x.UserId).IsUnique();
        b.HasOne<ApplicationUser>().WithOne().HasForeignKey<Merchant>(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class MerchantAddressConfiguration : IEntityTypeConfiguration<MerchantAddress>
{
    public void Configure(EntityTypeBuilder<MerchantAddress> b)
    {
        b.ToTable("MerchantAddress");
        b.HasKey(x => x.Id);
        b.Property(x => x.BranchName).HasMaxLength(200).IsRequired();
        b.Property(x => x.Address).HasMaxLength(500).IsRequired();
        b.Property(x => x.ContactPhone).HasMaxLength(32).IsRequired();
        b.Property(x => x.Latitude).HasPrecision(9, 6);
        b.Property(x => x.Longitude).HasPrecision(9, 6);

        // FR-MA-02: at most one active default address per merchant.
        b.HasIndex(x => x.MerchantId)
            .HasDatabaseName("UX_MerchantAddress_OneDefault")
            .IsUnique()
            .HasFilter("[IsDefault] = 1 AND [IsActive] = 1");

        b.HasOne<Merchant>().WithMany().HasForeignKey(x => x.MerchantId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Zone>().WithMany().HasForeignKey(x => x.ZoneId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class CourierConfiguration : IEntityTypeConfiguration<Courier>
{
    public void Configure(EntityTypeBuilder<Courier> b)
    {
        b.ToTable("Courier");
        b.HasKey(x => x.Id);
        b.Property(x => x.BadgeNumber).HasMaxLength(32).IsRequired();
        b.HasIndex(x => x.BadgeNumber).IsUnique();
        b.Property(x => x.Phone).HasMaxLength(32).IsRequired();
        b.HasIndex(x => x.UserId).IsUnique();
        b.HasOne<ApplicationUser>().WithOne().HasForeignKey<Courier>(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class WarehouseStaffConfiguration : IEntityTypeConfiguration<WarehouseStaff>
{
    public void Configure(EntityTypeBuilder<WarehouseStaff> b)
    {
        b.ToTable("WarehouseStaff");
        b.HasKey(x => x.Id);
        b.Property(x => x.EmployeeNumber).HasMaxLength(32).IsRequired();
        b.HasIndex(x => x.EmployeeNumber).IsUnique();
        b.HasIndex(x => x.UserId).IsUnique();
        b.HasOne<ApplicationUser>().WithOne().HasForeignKey<WarehouseStaff>(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
        // WarehouseId: logical FK to operations.Warehouse, added in a later migration.
    }
}

internal sealed class DeviceTokenConfiguration : IEntityTypeConfiguration<DeviceToken>
{
    public void Configure(EntityTypeBuilder<DeviceToken> b)
    {
        b.ToTable("DeviceToken");
        b.HasKey(x => x.Id);
        b.Property(x => x.PushToken).HasMaxLength(512).IsRequired();
        b.HasIndex(x => x.PushToken).IsUnique();      // FR-ID-08: same token twice keeps one row
        b.Property(x => x.Platform).HasMaxLength(16).IsRequired();
        b.HasOne<ApplicationUser>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class ZoneConfiguration : IEntityTypeConfiguration<Zone>
{
    public void Configure(EntityTypeBuilder<Zone> b)
    {
        b.ToTable("Zone");
        b.HasKey(x => x.Id);
        b.Property(x => x.Name).HasMaxLength(100).IsRequired();
        b.HasIndex(x => x.Name).IsUnique();
    }
}