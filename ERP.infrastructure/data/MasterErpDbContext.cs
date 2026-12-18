using ERP.domain.entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ERP.infrastructure.data;

public class MasterErpDbContext : IdentityDbContext<ApplicationUser>
{
    public MasterErpDbContext(DbContextOptions<MasterErpDbContext> options)
        : base(options)
    {
    }

    public DbSet<Company> Companies => Set<Company>();
    public DbSet<CompanyDatabase> CompanyDatabases => Set<CompanyDatabase>();
    public DbSet<Device> Devices => Set<Device>();
    public DbSet<UserPermission> UserPermissions => Set<UserPermission>();
    public DbSet<CompanyAddOn> CompanyAddOns => Set<CompanyAddOn>();
    public DbSet<SubscriptionPayment> SubscriptionPayments => Set<SubscriptionPayment>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Company>(entity =>
        {
            entity.HasKey(c => c.CompanyId);
            entity.Property(c => c.CompanyCode).IsRequired().HasMaxLength(50);
            entity.Property(c => c.CompanyName).IsRequired().HasMaxLength(150);
            entity.Property(c => c.SubscriptionPlan).IsRequired().HasMaxLength(30);
            entity.HasIndex(c => c.CompanyCode).IsUnique();
        });

        builder.Entity<CompanyDatabase>(entity =>
        {
            entity.HasKey(cd => cd.CompanyDatabaseId);
            entity.Property(cd => cd.ServerName).IsRequired().HasMaxLength(200);
            entity.Property(cd => cd.DatabaseName).IsRequired().HasMaxLength(150);
            entity.Property(cd => cd.CredentialKey).IsRequired().HasMaxLength(100);
            entity.HasOne(cd => cd.Company).WithMany().HasForeignKey(cd => cd.CompanyId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Device>(entity =>
        {
            entity.HasKey(d => d.DeviceId);
            entity.Property(d => d.DeviceCode).IsRequired().HasMaxLength(50);
            entity.Property(d => d.DeviceName).IsRequired().HasMaxLength(150);
            entity.HasIndex(d => new { d.CompanyId, d.DeviceCode }).IsUnique();
            entity.HasOne(d => d.Company).WithMany(c => c.Devices).HasForeignKey(d => d.CompanyId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<ApplicationUser>(entity =>
        {
            entity.HasOne(u => u.Company).WithMany().HasForeignKey(u => u.CompanyId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<UserPermission>(entity =>
        {
            entity.HasKey(up => up.UserPermissionId);
            entity.Property(up => up.ModuleName).IsRequired().HasMaxLength(80);
            entity.HasIndex(up => new { up.UserId, up.ModuleName }).IsUnique();
            entity.HasOne<ApplicationUser>().WithMany(u => u.UserPermissions).HasForeignKey(up => up.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<CompanyAddOn>(entity =>
        {
            entity.HasKey(a => a.CompanyAddOnId);
            entity.Property(a => a.ModuleName).IsRequired().HasMaxLength(80);
            entity.Property(a => a.MonthlyPrice).HasPrecision(18, 2);
            entity.HasIndex(a => new { a.CompanyId, a.ModuleName }).IsUnique();
            entity.HasOne(a => a.Company).WithMany().HasForeignKey(a => a.CompanyId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<SubscriptionPayment>(entity =>
        {
            entity.HasKey(sp => sp.SubscriptionPaymentId);
            entity.Property(sp => sp.PlanName).IsRequired().HasMaxLength(30);
            entity.Property(sp => sp.PaymentMethod).IsRequired().HasMaxLength(40);
            entity.Property(sp => sp.BasePlanPrice).HasPrecision(18, 2);
            entity.Property(sp => sp.AddOnsPrice).HasPrecision(18, 2);
            entity.Property(sp => sp.TotalAmount).HasPrecision(18, 2);
            entity.HasOne(sp => sp.Company).WithMany().HasForeignKey(sp => sp.CompanyId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}