using ERP.api.Dtos;
using ERP.api.Services;
using ERP.domain.entities;
using ERP.infrastructure.services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ERP.api.Controllers;

[ApiController]
[Route("tenant/{companyId:int}/manufacturing")]
public class ManufacturingController : ControllerBase
{
    private readonly ITenantDbContextFactory _factory;

    public ManufacturingController(ITenantDbContextFactory factory) => _factory = factory;

    [HttpGet]
    public async Task<IActionResult> GetAll(int companyId)
    {
        await using var db = await _factory.CreateDbContextAsync(companyId);
        var list = await db.ProductionBatches
            .AsNoTracking()
            .Where(b => b.IsActive)
            .OrderByDescending(b => b.ProducedAt)
            .Select(b => new
            {
                b.ProductionBatchId,
                b.BatchNumber,
                ProductName = b.Product.ProductName,
                b.QuantityProduced,
                b.ProductionCost,
                b.Notes,
                b.ProducedAt
            })
            .ToListAsync();
        return Ok(list);
    }

    [HttpPost]
    public async Task<IActionResult> Create(int companyId, [FromBody] CreateProductionBatchRequest req)
    {
        if (req.QuantityProduced <= 0 || req.ProductionCost < 0)
            return BadRequest(new { message = "QuantityProduced must be > 0." });

        await using var db = await _factory.CreateDbContextAsync(companyId);
        if (!await db.Products.AnyAsync(p => p.ProductId == req.ProductId && p.IsActive))
            return NotFound(new { message = "Product not found." });

        var batch = new ProductionBatch
        {
            BatchNumber = CodeGenerator.Temp(),
            ProductId = req.ProductId,
            QuantityProduced = req.QuantityProduced,
            ProductionCost = req.ProductionCost,
            Notes = req.Notes?.Trim() ?? string.Empty,
            ProducedAt = DateTime.UtcNow,
            IsActive = true
        };
        db.ProductionBatches.Add(batch);
        await db.SaveChangesAsync();

        batch.BatchNumber = CodeGenerator.Format("BTH", batch.ProductionBatchId);

        // Add baked/produced units directly to Inventory
        var inv = await db.Inventories.FirstOrDefaultAsync(i => i.ProductId == req.ProductId);
        if (inv is null)
        {
            db.Inventories.Add(new Inventory { ProductId = req.ProductId, QuantityOnHand = req.QuantityProduced, ReorderLevel = 5m, LastUpdated = DateTime.UtcNow });
        }
        else
        {
            inv.QuantityOnHand += req.QuantityProduced;
            inv.LastUpdated = DateTime.UtcNow;
        }

        await db.SaveChangesAsync();
        return Created($"/tenant/{companyId}/manufacturing/{batch.ProductionBatchId}", batch);
    }
}