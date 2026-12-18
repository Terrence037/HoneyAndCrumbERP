using ERP.api.Dtos;
using ERP.api.Services;
using ERP.domain.entities;
using ERP.infrastructure.services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ERP.api.Controllers;

[ApiController]
[Route("tenant/{companyId:int}/procurement")]
public class ProcurementController : ControllerBase
{
    private readonly ITenantDbContextFactory _factory;

    public ProcurementController(ITenantDbContextFactory factory) => _factory = factory;

    [HttpGet]
    public async Task<IActionResult> GetAll(int companyId)
    {
        await using var db = await _factory.CreateDbContextAsync(companyId);
        var list = await db.PurchaseOrders
            .AsNoTracking()
            .Where(p => p.IsActive)
            .OrderByDescending(p => p.OrderDate)
            .Select(p => new
            {
                p.PurchaseOrderId,
                p.PoNumber,
                SupplierName = p.Supplier.SupplierName,
                ProductName = p.Product.ProductName,
                p.Quantity,
                p.UnitCost,
                p.TotalCost,
                p.Status,
                p.OrderDate
            })
            .ToListAsync();
        return Ok(list);
    }

    [HttpPost]
    public async Task<IActionResult> Create(int companyId, [FromBody] CreatePurchaseOrderRequest req)
    {
        if (req.Quantity <= 0 || req.UnitCost < 0)
            return BadRequest(new { message = "Quantity must be > 0 and UnitCost >= 0." });

        await using var db = await _factory.CreateDbContextAsync(companyId);
        if (!await db.Suppliers.AnyAsync(s => s.SupplierId == req.SupplierId && s.IsActive))
            return NotFound(new { message = "Supplier not found." });
        if (!await db.Products.AnyAsync(p => p.ProductId == req.ProductId && p.IsActive))
            return NotFound(new { message = "Product not found." });

        var po = new PurchaseOrder
        {
            PoNumber = CodeGenerator.Temp(),
            SupplierId = req.SupplierId,
            ProductId = req.ProductId,
            Quantity = req.Quantity,
            UnitCost = req.UnitCost,
            TotalCost = req.Quantity * req.UnitCost,
            Status = req.ReceiveNow ? "Received" : "Pending",
            OrderDate = DateTime.UtcNow,
            IsActive = true
        };
        db.PurchaseOrders.Add(po);
        await db.SaveChangesAsync();

        po.PoNumber = CodeGenerator.Format("PO", po.PurchaseOrderId);

        if (req.ReceiveNow)
        {
            var inv = await db.Inventories.FirstOrDefaultAsync(i => i.ProductId == req.ProductId);
            if (inv is null)
            {
                db.Inventories.Add(new Inventory { ProductId = req.ProductId, QuantityOnHand = req.Quantity, ReorderLevel = 5m, LastUpdated = DateTime.UtcNow });
            }
            else
            {
                inv.QuantityOnHand += req.Quantity;
                inv.LastUpdated = DateTime.UtcNow;
            }
        }

        await db.SaveChangesAsync();
        return Created($"/tenant/{companyId}/procurement/{po.PurchaseOrderId}", po);
    }
}