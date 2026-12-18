using ERP.domain.entities;
using Microsoft.EntityFrameworkCore;

namespace ERP.infrastructure.data;

public class TenantErpDbContext : DbContext
{
    public TenantErpDbContext(DbContextOptions<TenantErpDbContext> options)
        : base(options)
    {
    }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<Inventory> Inventories => Set<Inventory>();
    public DbSet<RecipeItem> RecipeItems => Set<RecipeItem>();
    public DbSet<StockTransaction> StockTransactions => Set<StockTransaction>();
    public DbSet<PurchaseOrder> PurchaseOrders => Set<PurchaseOrder>();
    public DbSet<ProductionBatch> ProductionBatches => Set<ProductionBatch>();
    public DbSet<Branch> Branches => Set<Branch>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<PayrollRecord> PayrollRecords => Set<PayrollRecord>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Payment> Payments => Set<Payment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(c => c.CategoryId);
            entity.Property(c => c.CategoryCode).IsRequired().HasMaxLength(50);
            entity.Property(c => c.CategoryName).IsRequired().HasMaxLength(100);
            entity.HasIndex(c => c.CategoryCode).IsUnique();
            entity.HasIndex(c => c.CategoryName).IsUnique();
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(p => p.ProductId);
            entity.Property(p => p.ProductCode).IsRequired().HasMaxLength(50);
            entity.Property(p => p.ProductName).IsRequired().HasMaxLength(150);
            entity.Property(p => p.ItemType).IsRequired().HasMaxLength(20);
            entity.Property(p => p.Unit).IsRequired().HasMaxLength(20);
            entity.Property(p => p.UnitPrice).HasPrecision(18, 2);
            entity.HasIndex(p => p.ProductCode).IsUnique();
            entity.HasOne(p => p.Category).WithMany().HasForeignKey(p => p.CategoryId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(c => c.CustomerId);
            entity.Property(c => c.CustomerCode).IsRequired().HasMaxLength(50);
            entity.Property(c => c.CustomerName).IsRequired().HasMaxLength(150);
            entity.HasIndex(c => c.CustomerCode).IsUnique();
        });

        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.HasKey(s => s.SupplierId);
            entity.Property(s => s.SupplierCode).IsRequired().HasMaxLength(50);
            entity.Property(s => s.SupplierName).IsRequired().HasMaxLength(150);
            entity.HasIndex(s => s.SupplierCode).IsUnique();
        });

        modelBuilder.Entity<Inventory>(entity =>
        {
            entity.HasKey(i => i.InventoryId);
            entity.Property(i => i.QuantityOnHand).HasPrecision(18, 2);
            entity.Property(i => i.ReorderLevel).HasPrecision(18, 2);
            entity.HasIndex(i => i.ProductId).IsUnique();
            entity.HasOne(i => i.Product).WithMany().HasForeignKey(i => i.ProductId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<RecipeItem>(entity =>
        {
            entity.HasKey(r => r.RecipeItemId);
            entity.Property(r => r.QuantityRequired).HasPrecision(18, 2);
            entity.HasIndex(r => new { r.ProductId, r.IngredientProductId }).IsUnique();
            entity.HasOne(r => r.Product).WithMany().HasForeignKey(r => r.ProductId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(r => r.Ingredient).WithMany().HasForeignKey(r => r.IngredientProductId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<StockTransaction>(entity =>
        {
            entity.HasKey(t => t.StockTransactionId);
            entity.Property(t => t.TransactionType).IsRequired().HasMaxLength(40);
            entity.Property(t => t.ReferenceNumber).HasMaxLength(50);
            entity.Property(t => t.QuantityChange).HasPrecision(18, 2);
            entity.Property(t => t.BalanceAfter).HasPrecision(18, 2);
            entity.Property(t => t.UnitCost).HasPrecision(18, 2);
            entity.HasOne(t => t.Product).WithMany().HasForeignKey(t => t.ProductId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<PurchaseOrder>(entity =>
        {
            entity.HasKey(po => po.PurchaseOrderId);
            entity.Property(po => po.PoNumber).IsRequired().HasMaxLength(50);
            entity.Property(po => po.Status).IsRequired().HasMaxLength(30);
            entity.Property(po => po.Quantity).HasPrecision(18, 2);
            entity.Property(po => po.UnitCost).HasPrecision(18, 2);
            entity.Property(po => po.TotalCost).HasPrecision(18, 2);
            entity.HasIndex(po => po.PoNumber).IsUnique();
            entity.HasOne(po => po.Supplier).WithMany().HasForeignKey(po => po.SupplierId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(po => po.Product).WithMany().HasForeignKey(po => po.ProductId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ProductionBatch>(entity =>
        {
            entity.HasKey(b => b.ProductionBatchId);
            entity.Property(b => b.BatchNumber).IsRequired().HasMaxLength(50);
            entity.Property(b => b.QuantityProduced).HasPrecision(18, 2);
            entity.Property(b => b.ProductionCost).HasPrecision(18, 2);
            entity.HasIndex(b => b.BatchNumber).IsUnique();
            entity.HasOne(b => b.Product).WithMany().HasForeignKey(b => b.ProductId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Branch>(entity =>
        {
            entity.HasKey(b => b.BranchId);
            entity.Property(b => b.BranchCode).IsRequired().HasMaxLength(50);
            entity.Property(b => b.BranchName).IsRequired().HasMaxLength(150);
            entity.HasIndex(b => b.BranchCode).IsUnique();
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.EmployeeId);
            entity.Property(e => e.EmployeeCode).IsRequired().HasMaxLength(50);
            entity.Property(e => e.FullName).IsRequired().HasMaxLength(150);
            entity.Property(e => e.Position).HasMaxLength(100);
            entity.Property(e => e.BaseSalary).HasPrecision(18, 2);
            entity.HasIndex(e => e.EmployeeCode).IsUnique();
            entity.HasOne(e => e.Branch).WithMany().HasForeignKey(e => e.BranchId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<PayrollRecord>(entity =>
        {
            entity.HasKey(p => p.PayrollRecordId);
            entity.Property(p => p.PayPeriod).IsRequired().HasMaxLength(60);
            entity.Property(p => p.PaySchedule).IsRequired().HasMaxLength(30);
            entity.Property(p => p.Status).IsRequired().HasMaxLength(30);
            entity.Property(p => p.BasicPay).HasPrecision(18, 2);
            entity.Property(p => p.OvertimeHolidayPay).HasPrecision(18, 2);
            entity.Property(p => p.TaxableAllowances).HasPrecision(18, 2);
            entity.Property(p => p.NonTaxableAllowances).HasPrecision(18, 2);
            entity.Property(p => p.AbsencesTardiness).HasPrecision(18, 2);
            entity.Property(p => p.GrossPay).HasPrecision(18, 2);
            entity.Property(p => p.SssContribution).HasPrecision(18, 2);
            entity.Property(p => p.PhilHealthContribution).HasPrecision(18, 2);
            entity.Property(p => p.PagIbigContribution).HasPrecision(18, 2);
            entity.Property(p => p.TaxableIncome).HasPrecision(18, 2);
            entity.Property(p => p.WithholdingTax).HasPrecision(18, 2);
            entity.Property(p => p.OtherDeductions).HasPrecision(18, 2);
            entity.Property(p => p.Deductions).HasPrecision(18, 2);
            entity.Property(p => p.NetPay).HasPrecision(18, 2);
            entity.HasOne(p => p.Employee).WithMany().HasForeignKey(p => p.EmployeeId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(o => o.OrderId);
            entity.Property(o => o.OrderNumber).IsRequired().HasMaxLength(50);
            entity.Property(o => o.OrderStatus).IsRequired().HasMaxLength(30);
            entity.Property(o => o.PaymentStatus).IsRequired().HasMaxLength(30);
            entity.Property(o => o.TotalAmount).HasPrecision(18, 2);
            entity.Property(o => o.VatableSales).HasPrecision(18, 2);
            entity.Property(o => o.VatAmount).HasPrecision(18, 2);
            entity.Property(o => o.PaidAmount).HasPrecision(18, 2);
            entity.HasIndex(o => o.OrderNumber).IsUnique();
            entity.HasOne(o => o.Customer).WithMany().HasForeignKey(o => o.CustomerId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(o => o.Branch).WithMany().HasForeignKey(o => o.BranchId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(oi => oi.OrderItemId);
            entity.Property(oi => oi.Quantity).HasPrecision(18, 2);
            entity.Property(oi => oi.UnitPrice).HasPrecision(18, 2);
            entity.Property(oi => oi.LineTotal).HasPrecision(18, 2);
            entity.HasOne(oi => oi.Order).WithMany(o => o.Items).HasForeignKey(oi => oi.OrderId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(oi => oi.Product).WithMany().HasForeignKey(oi => oi.ProductId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(p => p.PaymentId);
            entity.Property(p => p.Amount).HasPrecision(18, 2);
            entity.Property(p => p.PaymentMethod).IsRequired().HasMaxLength(40);
            entity.HasOne(p => p.Order).WithMany(o => o.Payments).HasForeignKey(p => p.OrderId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}