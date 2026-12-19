using ERP.api.Security;
using ERP.domain.entities;
using ERP.infrastructure.services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ERP.api.Controllers;

[ApiController]
[Route("sync/tenant/{companyId:int}")]
public class SyncController : ControllerBase
{
    private readonly ITenantDbContextFactory _factory;

    public SyncController(ITenantDbContextFactory factory) => _factory = factory;

    [HttpGet("export")]
    public async Task<IActionResult> Export(int companyId)
    {
        await using var db = await _factory.CreateDbContextAsync(companyId);

        var categories = await db.Categories.AsNoTracking().ToListAsync();
        var products = await db.Products.AsNoTracking().Include(p => p.Category)
            .Select(p => new ProductSyncDto
            {
                ProductCode = p.ProductCode,
                ProductName = p.ProductName,
                CategoryName = p.Category != null ? p.Category.CategoryName : null,
                UnitPrice = p.UnitPrice,
                IsActive = p.IsActive,
                ArchivedAt = p.ArchivedAt,
                CreatedAt = p.CreatedAt
            }).ToListAsync();

        var inventories = await db.Inventories.AsNoTracking().Include(i => i.Product)
            .Select(i => new InventorySyncDto
            {
                ProductCode = i.Product.ProductCode,
                QuantityOnHand = i.QuantityOnHand,
                ReorderLevel = i.ReorderLevel,
                LastUpdated = i.LastUpdated
            }).ToListAsync();

        var customers = await db.Customers.AsNoTracking().ToListAsync();
        var suppliers = await db.Suppliers.AsNoTracking().ToListAsync();
        var branches = await db.Branches.AsNoTracking().ToListAsync();
        var employees = await db.Employees.AsNoTracking().ToListAsync();

        var orders = await db.Orders.AsNoTracking()
            .Include(o => o.Customer)
            .Include(o => o.Items).ThenInclude(i => i.Product)
            .Include(o => o.Payments)
            .Select(o => new OrderSyncDto
            {
                OrderNumber = o.OrderNumber,
                CustomerCode = o.Customer.CustomerCode,
                OrderDate = o.OrderDate,
                TotalAmount = o.TotalAmount,
                VatableSales = o.VatableSales,
                VatAmount = o.VatAmount,
                PaidAmount = o.PaidAmount,
                OrderStatus = o.OrderStatus,
                PaymentStatus = o.PaymentStatus,
                IsActive = o.IsActive,
                ArchivedAt = o.ArchivedAt,
                Items = o.Items.Select(i => new OrderItemSyncDto
                {
                    ProductCode = i.Product.ProductCode,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    LineTotal = i.LineTotal
                }).ToList(),
                Payments = o.Payments.Select(p => new PaymentSyncDto
                {
                    Amount = p.Amount,
                    PaymentMethod = p.PaymentMethod,
                    ReferenceNumber = p.ReferenceNumber,
                    PaymentDate = p.PaymentDate
                }).ToList()
            }).ToListAsync();

        return Ok(new { categories, products, inventories, customers, suppliers, branches, employees, orders });
    }

    [RequireAccess(Roles = "SuperAdmin,Owner")]
    [HttpPost("import")]
    public async Task<IActionResult> Import(int companyId, [FromBody] TenantSnapshotDto snap)
    {
        await using var db = await _factory.CreateDbContextAsync(companyId);

        foreach (var cat in snap.Categories ?? new List<Category>())
        {
            if (!await db.Categories.AnyAsync(x => x.CategoryCode == cat.CategoryCode))
            {
                db.Categories.Add(new Category
                {
                    CategoryCode = cat.CategoryCode,
                    CategoryName = cat.CategoryName,
                    IsActive = cat.IsActive,
                    ArchivedAt = cat.ArchivedAt,
                    CreatedAt = cat.CreatedAt
                });
            }
        }
        await db.SaveChangesAsync();

        var catMap = await db.Categories.ToDictionaryAsync(c => c.CategoryName, c => c.CategoryId, StringComparer.OrdinalIgnoreCase);

        foreach (var p in snap.Products ?? new List<ProductSyncDto>())
        {
            if (!await db.Products.AnyAsync(x => x.ProductCode == p.ProductCode))
            {
                int? catId = null;
                if (!string.IsNullOrWhiteSpace(p.CategoryName) && catMap.TryGetValue(p.CategoryName, out var foundCatId))
                    catId = foundCatId;

                db.Products.Add(new Product
                {
                    ProductCode = p.ProductCode,
                    ProductName = p.ProductName,
                    CategoryId = catId,
                    UnitPrice = p.UnitPrice,
                    IsActive = p.IsActive,
                    ArchivedAt = p.ArchivedAt,
                    CreatedAt = p.CreatedAt
                });
            }
        }
        await db.SaveChangesAsync();

        var prodMap = await db.Products.ToDictionaryAsync(p => p.ProductCode, p => p.ProductId);
        foreach (var inv in snap.Inventories ?? new List<InventorySyncDto>())
        {
            if (prodMap.TryGetValue(inv.ProductCode, out var pid))
            {
                var existingInv = await db.Inventories.FirstOrDefaultAsync(i => i.ProductId == pid);
                if (existingInv is null)
                {
                    db.Inventories.Add(new Inventory
                    {
                        ProductId = pid,
                        QuantityOnHand = inv.QuantityOnHand,
                        ReorderLevel = inv.ReorderLevel,
                        LastUpdated = inv.LastUpdated
                    });
                }
                else
                {
                    existingInv.QuantityOnHand = inv.QuantityOnHand;
                    existingInv.ReorderLevel = inv.ReorderLevel;
                    existingInv.LastUpdated = inv.LastUpdated;
                }
            }
        }

        foreach (var c in snap.Customers ?? new List<Customer>())
        {
            if (!await db.Customers.AnyAsync(x => x.CustomerCode == c.CustomerCode))
            {
                db.Customers.Add(new Customer
                {
                    CustomerCode = c.CustomerCode,
                    CustomerName = c.CustomerName,
                    ContactNumber = c.ContactNumber,
                    Email = c.Email,
                    Address = c.Address,
                    IsActive = c.IsActive,
                    ArchivedAt = c.ArchivedAt,
                    CreatedAt = c.CreatedAt
                });
            }
        }

        foreach (var s in snap.Suppliers ?? new List<Supplier>())
        {
            if (!await db.Suppliers.AnyAsync(x => x.SupplierCode == s.SupplierCode))
            {
                db.Suppliers.Add(new Supplier
                {
                    SupplierCode = s.SupplierCode,
                    SupplierName = s.SupplierName,
                    ContactPerson = s.ContactPerson,
                    ContactNumber = s.ContactNumber,
                    Email = s.Email,
                    Address = s.Address,
                    IsActive = s.IsActive,
                    ArchivedAt = s.ArchivedAt,
                    CreatedAt = s.CreatedAt
                });
            }
        }

        foreach (var b in snap.Branches ?? new List<Branch>())
        {
            if (!await db.Branches.AnyAsync(x => x.BranchCode == b.BranchCode))
            {
                db.Branches.Add(new Branch
                {
                    BranchCode = b.BranchCode,
                    BranchName = b.BranchName,
                    Address = b.Address,
                    ContactNumber = b.ContactNumber,
                    IsActive = b.IsActive,
                    ArchivedAt = b.ArchivedAt,
                    CreatedAt = b.CreatedAt
                });
            }
        }

        foreach (var e in snap.Employees ?? new List<Employee>())
        {
            if (!await db.Employees.AnyAsync(x => x.EmployeeCode == e.EmployeeCode))
            {
                db.Employees.Add(new Employee
                {
                    EmployeeCode = e.EmployeeCode,
                    FullName = e.FullName,
                    Position = e.Position,
                    BaseSalary = e.BaseSalary,
                    HireDate = e.HireDate,
                    IsActive = e.IsActive,
                    ArchivedAt = e.ArchivedAt
                });
            }
        }

        await db.SaveChangesAsync();

        // Sync Orders, Items, and Payments
        var custMap = await db.Customers.ToDictionaryAsync(c => c.CustomerCode, c => c.CustomerId);
        foreach (var ord in snap.Orders ?? new List<OrderSyncDto>())
        {
            if (await db.Orders.AnyAsync(o => o.OrderNumber == ord.OrderNumber))
                continue;
            if (!custMap.TryGetValue(ord.CustomerCode, out var cid))
                continue;

            var newOrder = new Order
            {
                OrderNumber = ord.OrderNumber,
                CustomerId = cid,
                OrderDate = ord.OrderDate,
                TotalAmount = ord.TotalAmount,
                VatableSales = ord.VatableSales,
                VatAmount = ord.VatAmount,
                PaidAmount = ord.PaidAmount,
                OrderStatus = ord.OrderStatus,
                PaymentStatus = ord.PaymentStatus,
                IsActive = ord.IsActive,
                ArchivedAt = ord.ArchivedAt
            };

            foreach (var it in ord.Items)
            {
                if (prodMap.TryGetValue(it.ProductCode, out var pid))
                {
                    newOrder.Items.Add(new OrderItem
                    {
                        ProductId = pid,
                        Quantity = it.Quantity,
                        UnitPrice = it.UnitPrice,
                        LineTotal = it.LineTotal
                    });
                }
            }

            foreach (var pay in ord.Payments)
            {
                newOrder.Payments.Add(new Payment
                {
                    Amount = pay.Amount,
                    PaymentMethod = pay.PaymentMethod,
                    ReferenceNumber = pay.ReferenceNumber,
                    PaymentDate = pay.PaymentDate
                });
            }

            db.Orders.Add(newOrder);
        }

        await db.SaveChangesAsync();
        return Ok(new { message = "Local backup refreshed." });
    }
}

public class ProductSyncDto
{
    public string ProductCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string? CategoryName { get; set; }
    public decimal UnitPrice { get; set; }
    public bool IsActive { get; set; }
    public DateTime? ArchivedAt { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class InventorySyncDto
{
    public string ProductCode { get; set; } = string.Empty;
    public decimal QuantityOnHand { get; set; }
    public decimal ReorderLevel { get; set; }
    public DateTime LastUpdated { get; set; }
}

public class OrderItemSyncDto
{
    public string ProductCode { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
}

public class PaymentSyncDto
{
    public decimal Amount { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public string ReferenceNumber { get; set; } = string.Empty;
    public DateTime PaymentDate { get; set; }
}

public class OrderSyncDto
{
    public string OrderNumber { get; set; } = string.Empty;
    public string CustomerCode { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal VatableSales { get; set; }
    public decimal VatAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public string OrderStatus { get; set; } = string.Empty;
    public string PaymentStatus { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime? ArchivedAt { get; set; }
    public List<OrderItemSyncDto> Items { get; set; } = new();
    public List<PaymentSyncDto> Payments { get; set; } = new();
}

public class TenantSnapshotDto
{
    public List<Category>? Categories { get; set; }
    public List<ProductSyncDto>? Products { get; set; }
    public List<InventorySyncDto>? Inventories { get; set; }
    public List<Customer>? Customers { get; set; }
    public List<Supplier>? Suppliers { get; set; }
    public List<Branch>? Branches { get; set; }
    public List<Employee>? Employees { get; set; }
    public List<OrderSyncDto>? Orders { get; set; }
}