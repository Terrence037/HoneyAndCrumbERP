using ERP.api.Dtos;
using ERP.api.Services;
using ERP.domain.entities;
using ERP.infrastructure.services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ERP.api.Controllers;

[ApiController]
[Route("tenant/{companyId:int}/orders")]
public class OrdersController : ControllerBase
{
    private readonly ITenantDbContextFactory _factory;

    public OrdersController(ITenantDbContextFactory factory) => _factory = factory;

    [HttpGet]
    public async Task<IActionResult> GetAll(int companyId, [FromQuery] DateTime? from, [FromQuery] DateTime? to, [FromQuery] bool includeArchived = false)
    {
        await using var db = await _factory.CreateDbContextAsync(companyId);
        var query = db.Orders.AsNoTracking().AsQueryable();
        if (!includeArchived) query = query.Where(o => o.IsActive);
        if (from.HasValue) query = query.Where(o => o.OrderDate >= from.Value.Date);
        if (to.HasValue) query = query.Where(o => o.OrderDate < to.Value.Date.AddDays(1));

        var list = await query
            .OrderByDescending(o => o.OrderDate)
            .Select(o => new
            {
                o.OrderId,
                o.OrderNumber,
                o.CustomerId,
                CustomerName = o.Customer.CustomerName,
                o.BranchId,
                BranchName = o.Branch != null ? o.Branch.BranchName : "(Main)",
                o.OrderDate,
                o.TotalAmount,
                o.PaidAmount,
                Balance = o.TotalAmount - o.PaidAmount,
                o.OrderStatus,
                o.PaymentStatus,
                o.IsActive,
                o.ArchivedAt
            })
            .ToListAsync();

        return Ok(list);
    }

    [HttpPost]
    public async Task<IActionResult> Create(int companyId, [FromBody] CreateOrderRequest req)
    {
        if (req.Items is null || req.Items.Count == 0)
            return BadRequest(new { message = "Order must have at least one item." });

        await using var db = await _factory.CreateDbContextAsync(companyId);
        if (!await db.Customers.AnyAsync(c => c.CustomerId == req.CustomerId))
            return NotFound(new { message = "Customer not found." });

        var productIds = req.Items.Select(i => i.ProductId).Distinct().ToList();
        var products = await db.Products.Where(p => productIds.Contains(p.ProductId)).ToDictionaryAsync(p => p.ProductId);

        var order = new Order
        {
            OrderNumber = CodeGenerator.Temp(),
            CustomerId = req.CustomerId,
            BranchId = req.BranchId,
            OrderDate = DateTime.UtcNow,
            OrderStatus = "Pending",
            PaymentStatus = "Unpaid",
            IsActive = true
        };

        decimal total = 0;
        foreach (var line in req.Items)
        {
            if (!products.TryGetValue(line.ProductId, out var product))
                return BadRequest(new { message = $"Product {line.ProductId} not found." });

            var lineTotal = product.UnitPrice * line.Quantity;
            total += lineTotal;
            order.Items.Add(new OrderItem
            {
                ProductId = line.ProductId,
                Quantity = line.Quantity,
                UnitPrice = product.UnitPrice,
                LineTotal = lineTotal
            });

            var inv = await db.Inventories.FirstOrDefaultAsync(i => i.ProductId == line.ProductId);
            if (inv is not null)
            {
                inv.QuantityOnHand = Math.Max(0, inv.QuantityOnHand - line.Quantity);
                inv.LastUpdated = DateTime.UtcNow;
            }
        }

        order.TotalAmount = total;
        db.Orders.Add(order);
        await db.SaveChangesAsync();

        order.OrderNumber = CodeGenerator.Format("ORD", order.OrderId);
        await db.SaveChangesAsync();

        return Created($"/tenant/{companyId}/orders/{order.OrderId}", new
        {
            order.OrderId,
            order.OrderNumber,
            order.TotalAmount,
            order.OrderStatus,
            order.PaymentStatus
        });
    }

    [HttpPut("{orderId:int}/status")]
    public async Task<IActionResult> UpdateStatus(int companyId, int orderId, [FromBody] UpdateOrderStatusRequest req)
    {
        await using var db = await _factory.CreateDbContextAsync(companyId);
        var order = await db.Orders.FirstOrDefaultAsync(o => o.OrderId == orderId);
        if (order is null) return NotFound();

        order.OrderStatus = req.OrderStatus.Trim();
        await db.SaveChangesAsync();
        return Ok(new { order.OrderId, order.OrderNumber, order.OrderStatus });
    }

    [HttpPut("{orderId:int}/archive")]
    public async Task<IActionResult> Archive(int companyId, int orderId)
    {
        await using var db = await _factory.CreateDbContextAsync(companyId);
        var order = await db.Orders.FirstOrDefaultAsync(o => o.OrderId == orderId);
        if (order is null) return NotFound();
        order.IsActive = false;
        order.ArchivedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return Ok(order);
    }

    [HttpPut("{orderId:int}/restore")]
    public async Task<IActionResult> Restore(int companyId, int orderId)
    {
        await using var db = await _factory.CreateDbContextAsync(companyId);
        var order = await db.Orders.FirstOrDefaultAsync(o => o.OrderId == orderId);
        if (order is null) return NotFound();
        order.IsActive = true;
        order.ArchivedAt = null;
        await db.SaveChangesAsync();
        return Ok(order);
    }

    [HttpPost("{orderId:int}/payments")]
    public async Task<IActionResult> RecordPayment(int companyId, int orderId, [FromBody] CreatePaymentRequest req)
    {
        if (req.Amount <= 0)
            return BadRequest(new { message = "Payment amount must be greater than zero." });

        await using var db = await _factory.CreateDbContextAsync(companyId);
        var order = await db.Orders.FirstOrDefaultAsync(o => o.OrderId == orderId);
        if (order is null) return NotFound(new { message = "Order not found." });

        var payment = new Payment
        {
            OrderId = orderId,
            Amount = req.Amount,
            PaymentMethod = string.IsNullOrWhiteSpace(req.PaymentMethod) ? "Cash" : req.PaymentMethod.Trim(),
            ReferenceNumber = req.ReferenceNumber?.Trim() ?? string.Empty,
            PaymentDate = DateTime.UtcNow
        };

        db.Payments.Add(payment);
        order.PaidAmount += req.Amount;
        order.PaymentStatus = order.PaidAmount >= order.TotalAmount ? "Paid" : "Partial";

        await db.SaveChangesAsync();
        return Ok(new
        {
            payment.PaymentId,
            order.OrderId,
            order.OrderNumber,
            order.TotalAmount,
            order.PaidAmount,
            order.PaymentStatus
        });
    }
}