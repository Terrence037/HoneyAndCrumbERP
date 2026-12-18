using ERP.api.Dtos;
using ERP.api.Services;
using ERP.domain.entities;
using ERP.infrastructure.services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ERP.api.Controllers;

[ApiController]
[Route("tenant/{companyId:int}/suppliers")]
public class SuppliersController : ControllerBase
{
    private readonly ITenantDbContextFactory _factory;

    public SuppliersController(ITenantDbContextFactory factory) => _factory = factory;

    [HttpGet]
    public async Task<IActionResult> GetAll(int companyId, [FromQuery] bool includeArchived = false)
    {
        await using var db = await _factory.CreateDbContextAsync(companyId);
        var query = db.Suppliers.AsNoTracking().AsQueryable();
        if (!includeArchived) query = query.Where(s => s.IsActive);

        return Ok(await query.OrderBy(s => s.SupplierName).ToListAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Create(int companyId, [FromBody] CreateSupplierRequest req)
    {
        await using var db = await _factory.CreateDbContextAsync(companyId);

        bool auto = string.IsNullOrWhiteSpace(req.SupplierCode);
        if (!auto && await db.Suppliers.AnyAsync(s => s.SupplierCode == req.SupplierCode!.Trim()))
            return Conflict(new { message = $"SupplierCode '{req.SupplierCode}' already exists." });

        var supplier = new Supplier
        {
            SupplierCode = auto ? CodeGenerator.Temp() : req.SupplierCode!.Trim(),
            SupplierName = req.SupplierName.Trim(),
            ContactPerson = req.ContactPerson.Trim(),
            ContactNumber = req.ContactNumber.Trim(),
            Email = req.Email.Trim(),
            Address = req.Address.Trim(),
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        db.Suppliers.Add(supplier);
        await db.SaveChangesAsync();

        if (auto)
        {
            supplier.SupplierCode = CodeGenerator.Format("SUP", supplier.SupplierId);
            await db.SaveChangesAsync();
        }

        return Created($"/tenant/{companyId}/suppliers/{supplier.SupplierId}", supplier);
    }

        [HttpPut("{supplierId:int}")]
    public async Task<IActionResult> Update(int companyId, int supplierId, [FromBody] CreateSupplierRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.SupplierName))
            return BadRequest(new { message = "Supplier Name is required." });

        await using var db = await _factory.CreateDbContextAsync(companyId);
        var supplier = await db.Suppliers.FirstOrDefaultAsync(s => s.SupplierId == supplierId);
        if (supplier is null) return NotFound();

        supplier.SupplierName = req.SupplierName.Trim();
        supplier.ContactPerson = (req.ContactPerson ?? string.Empty).Trim();
        supplier.ContactNumber = (req.ContactNumber ?? string.Empty).Trim();
        supplier.Email = (req.Email ?? string.Empty).Trim();
        supplier.Address = (req.Address ?? string.Empty).Trim();

        await db.SaveChangesAsync();
        return Ok(supplier);
    }

    [HttpPut("{supplierId:int}/archive")]
    public async Task<IActionResult> Archive(int companyId, int supplierId)
    {
        await using var db = await _factory.CreateDbContextAsync(companyId);
        var supplier = await db.Suppliers.FirstOrDefaultAsync(s => s.SupplierId == supplierId);
        if (supplier is null) return NotFound();
        supplier.IsActive = false;
        supplier.ArchivedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return Ok(supplier);
    }

    [HttpPut("{supplierId:int}/restore")]
    public async Task<IActionResult> Restore(int companyId, int supplierId)
    {
        await using var db = await _factory.CreateDbContextAsync(companyId);
        var supplier = await db.Suppliers.FirstOrDefaultAsync(s => s.SupplierId == supplierId);
        if (supplier is null) return NotFound();
        supplier.IsActive = true;
        supplier.ArchivedAt = null;
        await db.SaveChangesAsync();
        return Ok(supplier);
    }
}