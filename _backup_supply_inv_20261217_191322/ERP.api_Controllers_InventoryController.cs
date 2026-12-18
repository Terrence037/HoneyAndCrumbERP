using ERP.api.Dtos;
using ERP.domain.entities;
using ERP.infrastructure.services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ERP.api.Controllers;

[ApiController]
[Route("tenant/{companyId:int}/inventory")]
public class InventoryController : ControllerBase
{
    private readonly ITenantDbContextFactory _factory;

    public InventoryController(ITenantDbContextFactory factory) => _factory = factory;

    [HttpGet]
    public async Task<IActionResult> GetAll(int companyId)
    {
        await using var db = await _factory.CreateDbContextAsync(companyId);
        var items = await db.Inventories
            .AsNoTracking()
            .Include(i => i.Product)
            .OrderBy(i => i.Product.ProductName)
            .Select(i => new
            {
                i.InventoryId,
                i.ProductId,
                i.Product.ProductCode,
                i.Product.ProductName,
                i.QuantityOnHand,
                i.ReorderLevel,
                NeedsReorder = i.QuantityOnHand <= i.ReorderLevel,
                i.LastUpdated
            })
            .ToListAsync();

        return Ok(items);
    }

    [HttpPost]
    public async Task<IActionResult> Upsert(int companyId, [FromBody] UpsertInventoryRequest req)
    {
        await using var db = await _factory.CreateDbContextAsync(companyId);

        var productExists = await db.Products.AnyAsync(p => p.ProductId == req.ProductId);
        if (!productExists)
            return NotFound(new { message = "Product not found." });

        var existing = await db.Inventories.FirstOrDefaultAsync(i => i.ProductId == req.ProductId);
        if (existing is null)
        {
            existing = new Inventory
            {
                ProductId = req.ProductId,
                QuantityOnHand = req.QuantityOnHand,
                ReorderLevel = req.ReorderLevel,
                LastUpdated = DateTime.UtcNow
            };
            db.Inventories.Add(existing);
        }
        else
        {
            existing.QuantityOnHand = req.QuantityOnHand;
            existing.ReorderLevel = req.ReorderLevel;
            existing.LastUpdated = DateTime.UtcNow;
        }

        await db.SaveChangesAsync();
        return Ok(existing);
    }
}