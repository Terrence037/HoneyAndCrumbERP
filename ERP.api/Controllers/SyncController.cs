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
        var products = await db.Products.AsNoTracking().ToListAsync();
        var customers = await db.Customers.AsNoTracking().ToListAsync();
        var suppliers = await db.Suppliers.AsNoTracking().ToListAsync();
        var branches = await db.Branches.AsNoTracking().ToListAsync();
        var employees = await db.Employees.AsNoTracking().ToListAsync();

        return Ok(new { categories, products, customers, suppliers, branches, employees });
    }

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

        foreach (var p in snap.Products ?? new List<Product>())
        {
            if (!await db.Products.AnyAsync(x => x.ProductCode == p.ProductCode))
            {
                db.Products.Add(new Product
                {
                    ProductCode = p.ProductCode,
                    ProductName = p.ProductName,
                    UnitPrice = p.UnitPrice,
                    IsActive = p.IsActive,
                    ArchivedAt = p.ArchivedAt,
                    CreatedAt = p.CreatedAt
                });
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
        return Ok(new { message = "Local backup refreshed." });
    }
}

public class TenantSnapshotDto
{
    public List<Category>? Categories { get; set; }
    public List<Product>? Products { get; set; }
    public List<Customer>? Customers { get; set; }
    public List<Supplier>? Suppliers { get; set; }
    public List<Branch>? Branches { get; set; }
    public List<Employee>? Employees { get; set; }
}