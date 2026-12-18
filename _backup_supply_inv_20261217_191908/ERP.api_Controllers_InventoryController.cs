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
    public async Task<IActionResult> GetAll(int companyId, [FromQuery] string? itemType = null)
    {
        await using var db = await _factory.CreateDbContextAsync(companyId);
        var query = db.Inventories.AsNoTracking().Include(i => i.Product).Where(i => i.Product.IsActive);
        if (!string.IsNullOrWhiteSpace(itemType))
            query = query.Where(i => i.Product.ItemType == itemType.Trim());

        var items = await query
            .OrderBy(i => i.Product.ItemType)
            .ThenBy(i => i.Product.ProductName)
            .Select(i => new
            {
                i.InventoryId,
                i.ProductId,
                i.Product.ProductCode,
                i.Product.ProductName,
                i.Product.ItemType,
                i.Product.Unit,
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
        if (req.QuantityOnHand < 0 || req.ReorderLevel < 0)
            return BadRequest(new { message = "Quantities cannot be negative." });

        await using var db = await _factory.CreateDbContextAsync(companyId);
        var product = await db.Products.FirstOrDefaultAsync(p => p.ProductId == req.ProductId);
        if (product is null)
            return NotFound(new { message = "Product not found." });

        var existing = await db.Inventories.FirstOrDefaultAsync(i => i.ProductId == req.ProductId);
        decimal previousQty = existing?.QuantityOnHand ?? 0m;
        decimal delta = req.QuantityOnHand - previousQty;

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

        if (delta != 0)
        {
            db.StockTransactions.Add(new StockTransaction
            {
                ProductId = req.ProductId,
                TransactionType = "Manual Adjustment",
                ReferenceNumber = product.ProductCode,
                QuantityChange = delta,
                BalanceAfter = req.QuantityOnHand,
                UnitCost = product.UnitPrice,
                Notes = "Adjusted from Ingredients & Stock",
                TransactionDate = DateTime.UtcNow
            });
        }

        await db.SaveChangesAsync();
        return Ok(existing);
    }

    [HttpGet("transactions")]
    public async Task<IActionResult> GetTransactions(int companyId)
    {
        await using var db = await _factory.CreateDbContextAsync(companyId);
        var list = await db.StockTransactions
            .AsNoTracking()
            .OrderByDescending(t => t.TransactionDate)
            .ThenByDescending(t => t.StockTransactionId)
            .Select(t => new
            {
                t.StockTransactionId,
                t.ProductId,
                t.Product.ProductCode,
                t.Product.ProductName,
                t.Product.ItemType,
                t.Product.Unit,
                t.TransactionType,
                t.ReferenceNumber,
                t.QuantityChange,
                t.BalanceAfter,
                t.UnitCost,
                t.Notes,
                t.TransactionDate
            })
            .Take(250)
            .ToListAsync();

        return Ok(list);
    }
}