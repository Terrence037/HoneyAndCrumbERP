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
                p.SupplierId,
                SupplierName = p.Supplier.SupplierName,
                p.ProductId,
                ProductName = p.Product.ProductName,
                Unit = p.Product.Unit,
                p.Quantity,
                p.UnitCost,
                p.TotalCost,
                p.Status,
                p.OrderDate
            })
            .ToListAsync();
        return Ok(list);
    }

    [HttpGet("supplier-summary")]
    public async Task<IActionResult> GetSupplierSummary(int companyId)
    {
        await using var db = await _factory.CreateDbContextAsync(companyId);

        var suppliers = await db.Suppliers.AsNoTracking().Where(s => s.IsActive).ToListAsync();
        var pos = await db.PurchaseOrders.AsNoTracking().Where(p => p.IsActive).ToListAsync();

        var summary = suppliers.Select(s =>
        {
            var sPos = pos.Where(p => p.SupplierId == s.SupplierId).ToList();
            var received = sPos.Where(p => p.Status == "Received").ToList();
            var pending = sPos.Where(p => p.Status != "Received").ToList();
            return new
            {
                s.SupplierId,
                s.SupplierCode,
                s.SupplierName,
                TotalOrders = sPos.Count,
                ReceivedOrders = received.Count,
                TotalSpent = received.Sum(p => p.TotalCost),
                PendingAmount = pending.Sum(p => p.TotalCost),
                LastPurchaseDate = sPos.OrderByDescending(p => p.OrderDate).Select(p => (DateTime?)p.OrderDate).FirstOrDefault()
            };
        })
        .OrderByDescending(x => x.TotalSpent)
        .ThenBy(x => x.SupplierName)
        .ToList();

        return Ok(summary);
    }

    [HttpPost]
    public async Task<IActionResult> Create(int companyId, [FromBody] CreatePurchaseOrderRequest req)
    {
        if (req.Quantity <= 0 || req.UnitCost < 0)
            return BadRequest(new { message = "Quantity must be > 0 and UnitCost >= 0." });

        await using var db = await _factory.CreateDbContextAsync(companyId);
        var supplier = await db.Suppliers.FirstOrDefaultAsync(s => s.SupplierId == req.SupplierId && s.IsActive);
        if (supplier is null) return NotFound(new { message = "Supplier not found." });

        var product = await db.Products.FirstOrDefaultAsync(p => p.ProductId == req.ProductId && p.IsActive);
        if (product is null) return NotFound(new { message = "Product/Ingredient not found." });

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
            await ApplyPoReceiptAsync(db, po, supplier.SupplierName);
        }

        await db.SaveChangesAsync();
        return Created($"/tenant/{companyId}/procurement/{po.PurchaseOrderId}", po);
    }

    [HttpPut("{poId:int}/receive")]
    public async Task<IActionResult> MarkReceived(int companyId, int poId)
    {
        await using var db = await _factory.CreateDbContextAsync(companyId);
        var po = await db.PurchaseOrders.Include(p => p.Supplier).FirstOrDefaultAsync(p => p.PurchaseOrderId == poId);
        if (po is null) return NotFound();
        if (!po.IsActive)
            return BadRequest(new { message = "An archived purchase order cannot be received." });
        if (string.Equals(po.Status, "Received", StringComparison.OrdinalIgnoreCase))
            return BadRequest(new { message = "Purchase Order is already received." });

        po.Status = "Received";
        await ApplyPoReceiptAsync(db, po, po.Supplier.SupplierName);
        await db.SaveChangesAsync();
        return Ok(po);
    }

    private static async Task ApplyPoReceiptAsync(ERP.infrastructure.data.TenantErpDbContext db, PurchaseOrder po, string supplierName)
    {
        var inv = await db.Inventories.FirstOrDefaultAsync(i => i.ProductId == po.ProductId);
        if (inv is null)
        {
            inv = new Inventory { ProductId = po.ProductId, QuantityOnHand = po.Quantity, ReorderLevel = 5m, LastUpdated = DateTime.UtcNow };
            db.Inventories.Add(inv);
        }
        else
        {
            inv.QuantityOnHand += po.Quantity;
            inv.LastUpdated = DateTime.UtcNow;
        }

        db.StockTransactions.Add(new StockTransaction
        {
            ProductId = po.ProductId,
            TransactionType = "Purchase (PO)",
            ReferenceNumber = po.PoNumber,
            QuantityChange = po.Quantity,
            BalanceAfter = inv.QuantityOnHand,
            UnitCost = po.UnitCost,
            Notes = "Received from " + supplierName,
            TransactionDate = DateTime.UtcNow
        });
    }
}