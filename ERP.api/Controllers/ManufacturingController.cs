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
                b.ProductId,
                ProductName = b.Product.ProductName,
                Unit = b.Product.Unit,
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
        var product = await db.Products.FirstOrDefaultAsync(p => p.ProductId == req.ProductId && p.IsActive);
        if (product is null) return NotFound(new { message = "Product not found." });

        // Check & deduct Recipe Ingredients if configured
        var recipe = await db.RecipeItems
            .Include(r => r.Ingredient)
            .Where(r => r.ProductId == req.ProductId)
            .ToListAsync();

        var ingIds = recipe.Select(r => r.IngredientProductId).ToList();
        var ingInventories = await db.Inventories
            .Where(i => ingIds.Contains(i.ProductId))
            .ToDictionaryAsync(i => i.ProductId);

        foreach (var r in recipe)
        {
            decimal needed = r.QuantityRequired * req.QuantityProduced;
            decimal avail = ingInventories.TryGetValue(r.IngredientProductId, out var inv) ? inv.QuantityOnHand : 0m;
            if (avail < needed)
            {
                return BadRequest(new
                {
                    message = $"Insufficient ingredient '{r.Ingredient.ProductName}': need {needed:0.##} {r.Ingredient.Unit}, have {avail:0.##} {r.Ingredient.Unit}."
                });
            }
        }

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

        foreach (var r in recipe)
        {
            decimal needed = r.QuantityRequired * req.QuantityProduced;
            var ingInv = ingInventories[r.IngredientProductId];
            ingInv.QuantityOnHand -= needed;
            ingInv.LastUpdated = DateTime.UtcNow;

            db.StockTransactions.Add(new StockTransaction
            {
                ProductId = r.IngredientProductId,
                TransactionType = "Production Consumed",
                ReferenceNumber = batch.BatchNumber,
                QuantityChange = -needed,
                BalanceAfter = ingInv.QuantityOnHand,
                UnitCost = r.Ingredient.UnitPrice,
                Notes = "Used to bake " + product.ProductName,
                TransactionDate = DateTime.UtcNow
            });
        }

        var finInv = await db.Inventories.FirstOrDefaultAsync(i => i.ProductId == req.ProductId);
        if (finInv is null)
        {
            finInv = new Inventory { ProductId = req.ProductId, QuantityOnHand = req.QuantityProduced, ReorderLevel = 5m, LastUpdated = DateTime.UtcNow };
            db.Inventories.Add(finInv);
        }
        else
        {
            finInv.QuantityOnHand += req.QuantityProduced;
            finInv.LastUpdated = DateTime.UtcNow;
        }

        db.StockTransactions.Add(new StockTransaction
        {
            ProductId = req.ProductId,
            TransactionType = "Production Output",
            ReferenceNumber = batch.BatchNumber,
            QuantityChange = req.QuantityProduced,
            BalanceAfter = finInv.QuantityOnHand,
            UnitCost = req.ProductionCost / req.QuantityProduced,
            Notes = string.IsNullOrWhiteSpace(batch.Notes) ? "Baked batch" : batch.Notes,
            TransactionDate = DateTime.UtcNow
        });

        await db.SaveChangesAsync();
        return Created($"/tenant/{companyId}/manufacturing/{batch.ProductionBatchId}", batch);
    }
}