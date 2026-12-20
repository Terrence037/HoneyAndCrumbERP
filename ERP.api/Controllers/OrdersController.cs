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

    private static (decimal vatable, decimal vat) ComputePhVat(decimal vatInclusiveTotal)
    {
        var vatable = Math.Round(vatInclusiveTotal / 1.12m, 2, MidpointRounding.AwayFromZero);
        var vat = vatInclusiveTotal - vatable;
        return (vatable, vat);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        int companyId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] bool includeArchived = false, [FromQuery] int? branchId = null)
    {
        await using var db = await _factory.CreateDbContextAsync(companyId);
        var query = db.Orders.AsNoTracking().AsQueryable();
        if (!includeArchived) query = query.Where(o => o.IsActive);
        if (branchId.HasValue) query = branchId.Value == 0 ? query.Where(o => o.BranchId == null) : query.Where(o => o.BranchId == branchId.Value);

        if (from.HasValue)
        {
            var fromUtc = from.Value.Kind == DateTimeKind.Utc ? from.Value : from.Value.ToUniversalTime();
            query = query.Where(o => o.OrderDate >= fromUtc);
        }
        if (to.HasValue)
        {
            var toUtc = to.Value.Kind == DateTimeKind.Utc ? to.Value : to.Value.ToUniversalTime();
            query = query.Where(o => o.OrderDate < toUtc);
        }

        var raw = await query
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
                o.VatableSales,
                o.VatAmount,
                o.PaidAmount,
                o.OrderStatus,
                o.PaymentStatus,
                o.IsActive,
                o.ArchivedAt
            })
            .ToListAsync();

        var list = raw.Select(o =>
        {
            var vatCalc = o.VatableSales == 0 && o.TotalAmount > 0
                ? ComputePhVat(o.TotalAmount)
                : (o.VatableSales, o.VatAmount);

            return new
            {
                o.OrderId,
                o.OrderNumber,
                o.CustomerId,
                o.CustomerName,
                o.BranchId,
                o.BranchName,
                o.OrderDate,
                o.TotalAmount,
                VatableSales = vatCalc.Item1,
                VatAmount = vatCalc.Item2,
                o.PaidAmount,
                Balance = o.TotalAmount - o.PaidAmount,
                o.OrderStatus,
                o.PaymentStatus,
                o.IsActive,
                o.ArchivedAt
            };
        }).ToList();

        return Ok(list);
    }

    [HttpGet("{orderId:int}")]
    public async Task<IActionResult> GetBreakdown(int companyId, int orderId)
    {
        await using var db = await _factory.CreateDbContextAsync(companyId);

        var o = await db.Orders
            .AsNoTracking()
            .Where(x => x.OrderId == orderId)
            .Select(x => new
            {
                x.OrderId,
                x.OrderNumber,
                x.CustomerId,
                CustomerName = x.Customer.CustomerName,
                BranchId = x.BranchId,
                BranchName = x.Branch != null ? x.Branch.BranchName : "(Main)",
                x.OrderDate,
                x.TotalAmount,
                x.VatableSales,
                x.VatAmount,
                x.PaidAmount,
                x.OrderStatus,
                x.PaymentStatus,
                Items = x.Items.Select(i => new
                {
                    i.OrderItemId,
                    i.ProductId,
                    i.Product.ProductCode,
                    i.Product.ProductName,
                    i.Quantity,
                    i.UnitPrice,
                    i.LineTotal
                }).ToList(),
                Payments = x.Payments.OrderBy(p => p.PaymentDate).Select(p => new
                {
                    p.PaymentId,
                    p.Amount,
                    p.PaymentMethod,
                    p.ReferenceNumber,
                    p.PaymentDate
                }).ToList()
            })
            .FirstOrDefaultAsync();

        if (o is null) return NotFound(new { message = "Order not found." });

        var vatCalc = o.VatableSales == 0 && o.TotalAmount > 0
            ? ComputePhVat(o.TotalAmount)
            : (o.VatableSales, o.VatAmount);

        return Ok(new
        {
            o.OrderId,
            o.OrderNumber,
            o.CustomerId,
            o.CustomerName,
            o.BranchName,
            o.OrderDate,
            o.TotalAmount,
            VatableSales = vatCalc.Item1,
            VatAmount = vatCalc.Item2,
            o.PaidAmount,
            Balance = o.TotalAmount - o.PaidAmount,
            o.OrderStatus,
            o.PaymentStatus,
            o.Items,
            o.Payments
        });
    }

    [HttpPost]
    public async Task<IActionResult> Create(int companyId, [FromBody] CreateOrderRequest req)
    {
        if (req.Items is null || req.Items.Count == 0)
            return BadRequest(new { message = "Order must have at least one item." });

        foreach (var line in req.Items)
        {
            if (line.Quantity <= 0 || line.Quantity % 1 != 0)
                return BadRequest(new { message = "Quantity must be a positive whole number." });
        }

        await using var db = await _factory.CreateDbContextAsync(companyId);
        if (!await db.Customers.AnyAsync(c => c.CustomerId == req.CustomerId && c.IsActive))
            return NotFound(new { message = "Customer not found or archived." });

        var productIds = req.Items.Select(i => i.ProductId).Distinct().ToList();
        var products = await db.Products.Where(p => productIds.Contains(p.ProductId) && p.IsActive)
            .ToDictionaryAsync(p => p.ProductId);
        var inventories = await db.Inventories.Where(i => productIds.Contains(i.ProductId))
            .ToDictionaryAsync(i => i.ProductId);

        var requestedByProduct = req.Items
            .GroupBy(i => i.ProductId)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.Quantity));

        foreach (var kv in requestedByProduct)
        {
            if (!products.TryGetValue(kv.Key, out var prod))
                return BadRequest(new { message = $"Product {kv.Key} not found or archived." });

            if (inventories.TryGetValue(kv.Key, out var inv) && inv.QuantityOnHand < kv.Value)
            {
                return BadRequest(new
                {
                    message = $"Insufficient stock for '{prod.ProductName}': requested {kv.Value:0}, available {inv.QuantityOnHand:0}."
                });
            }
        }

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
        foreach (var kv in requestedByProduct)
        {
            var product = products[kv.Key];
            var qty = kv.Value;
            var lineTotal = product.UnitPrice * qty;
            total += lineTotal;

            order.Items.Add(new OrderItem
            {
                ProductId = kv.Key,
                Quantity = qty,
                UnitPrice = product.UnitPrice,
                LineTotal = lineTotal
            });

            if (inventories.TryGetValue(kv.Key, out var inv))
            {
                inv.QuantityOnHand -= qty;
                inv.LastUpdated = DateTime.UtcNow;
            }
        }

        var (vatable, vat) = ComputePhVat(total);
        order.TotalAmount = total;
        order.VatableSales = vatable;
        order.VatAmount = vat;

        db.Orders.Add(order);
        await db.SaveChangesAsync();

        order.OrderNumber = CodeGenerator.Format("ORD", order.OrderId);
        foreach (var kv in requestedByProduct) { if (inventories.TryGetValue(kv.Key, out var invLog)) { db.StockTransactions.Add(new StockTransaction { ProductId = kv.Key, TransactionType = "Order Sale", ReferenceNumber = order.OrderNumber, QuantityChange = -kv.Value, BalanceAfter = invLog.QuantityOnHand, UnitCost = products[kv.Key].UnitPrice, Notes = "POS Order", TransactionDate = DateTime.UtcNow }); } }
        await db.SaveChangesAsync();

        return Created($"/tenant/{companyId}/orders/{order.OrderId}", new
        {
            order.OrderId,
            order.OrderNumber,
            order.TotalAmount,
            order.VatableSales,
            order.VatAmount,
            order.OrderStatus,
            order.PaymentStatus
        });
    }

    [HttpPut("{orderId:int}/status")]
    public async Task<IActionResult> UpdateStatus(int companyId, int orderId, [FromBody] UpdateOrderStatusRequest req)
    {
        await using var db = await _factory.CreateDbContextAsync(companyId);
        var order = await db.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.OrderId == orderId);
        if (order is null) return NotFound();

        var allowedStatuses = new[] { "Pending", "Baking", "Ready", "Completed", "Cancelled" };
        string? nextStatus = allowedStatuses.FirstOrDefault(s =>
            string.Equals(s, req.OrderStatus?.Trim(), StringComparison.OrdinalIgnoreCase));
        if (nextStatus is null)
            return BadRequest(new { message = "Order status must be Pending, Baking, Ready, Completed or Cancelled." });
        if (string.Equals(order.OrderStatus, "Cancelled", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(nextStatus, "Cancelled", StringComparison.OrdinalIgnoreCase))
        {
            return BadRequest(new { message = "A cancelled order cannot be reopened." });
        }

        if (string.Equals(order.OrderStatus, "Completed", StringComparison.OrdinalIgnoreCase) &&
            string.Equals(nextStatus, "Cancelled", StringComparison.OrdinalIgnoreCase))
        {
            return BadRequest(new { message = "Completed orders cannot be cancelled." });
        }

        // Restore inventory if transitioning into Cancelled
        if (!string.Equals(order.OrderStatus, "Cancelled", StringComparison.OrdinalIgnoreCase) &&
            string.Equals(nextStatus, "Cancelled", StringComparison.OrdinalIgnoreCase))
        {
            foreach (var item in order.Items)
            {
                var inv = await db.Inventories.FirstOrDefaultAsync(i => i.ProductId == item.ProductId);
                if (inv is not null)
                {
                    inv.QuantityOnHand += item.Quantity;
                    inv.LastUpdated = DateTime.UtcNow;
                    db.StockTransactions.Add(new StockTransaction { ProductId = item.ProductId, TransactionType = "Cancel Restock", ReferenceNumber = order.OrderNumber, QuantityChange = item.Quantity, BalanceAfter = inv.QuantityOnHand, UnitCost = item.UnitPrice, Notes = "Order cancelled", TransactionDate = DateTime.UtcNow });
                }
            }
        }

        order.OrderStatus = nextStatus;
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

        if (!order.IsActive || string.Equals(order.OrderStatus, "Cancelled", StringComparison.OrdinalIgnoreCase))
            return BadRequest(new { message = "Cannot record payment for a cancelled or archived order." });

        decimal balance = order.TotalAmount - order.PaidAmount;
        if (balance <= 0)
            return BadRequest(new { message = "This order is already fully paid." });
        if (req.Amount > balance)
            return BadRequest(new { message = $"Amount (₱{req.Amount:N2}) exceeds remaining balance (₱{balance:N2})." });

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
            Balance = order.TotalAmount - order.PaidAmount,
            order.PaymentStatus
        });
    }
    [HttpPut("{orderId:int}")]
    public async Task<IActionResult> UpdateOrder(int companyId, int orderId, [FromBody] UpdateOrderRequest req)
    {
        if (req.Items is null || req.Items.Count == 0)
            return BadRequest(new { message = "Order must have at least one item." });

        foreach (var line in req.Items)
        {
            if (line.Quantity <= 0 || line.Quantity % 1 != 0)
                return BadRequest(new { message = "Quantity must be a positive whole number." });
        }

        await using var db = await _factory.CreateDbContextAsync(companyId);
        var order = await db.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.OrderId == orderId);

        if (order is null) return NotFound(new { message = "Order not found." });
        if (!order.IsActive || string.Equals(order.OrderStatus, "Cancelled", StringComparison.OrdinalIgnoreCase))
            return BadRequest(new { message = "Cancelled or archived orders cannot be edited." });

        if (!await db.Customers.AnyAsync(c => c.CustomerId == req.CustomerId && c.IsActive))
            return NotFound(new { message = "Customer not found or archived." });

        // Restore old stock first in memory, then validate & deduct new quantities
        var allProdIds = order.Items.Select(i => i.ProductId)
            .Concat(req.Items.Select(i => i.ProductId))
            .Distinct()
            .ToList();

        var products = await db.Products.Where(p => allProdIds.Contains(p.ProductId)).ToDictionaryAsync(p => p.ProductId);
        var inventories = await db.Inventories.Where(i => allProdIds.Contains(i.ProductId)).ToDictionaryAsync(i => i.ProductId);

        // Lines already on the order keep the price the customer was quoted; only new products use today's price.
        var originalPrices = order.Items
            .GroupBy(i => i.ProductId)
            .ToDictionary(g => g.Key, g => g.First().UnitPrice);

        foreach (var oldItem in order.Items)
        {
            if (inventories.TryGetValue(oldItem.ProductId, out var inv))
            {
                inv.QuantityOnHand += oldItem.Quantity;
            }
        }

        var requestedByProduct = req.Items
            .GroupBy(i => i.ProductId)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.Quantity));

        decimal newTotal = 0;
        foreach (var kv in requestedByProduct)
        {
            if (!products.TryGetValue(kv.Key, out var prod) || !prod.IsActive)
                return BadRequest(new { message = $"Product {kv.Key} not found or archived." });

            if (inventories.TryGetValue(kv.Key, out var inv))
            {
                if (inv.QuantityOnHand < kv.Value)
                {
                    return BadRequest(new
                    {
                        message = $"Insufficient stock for '{prod.ProductName}': requested {kv.Value:0}, available {inv.QuantityOnHand:0}."
                    });
                }
                inv.QuantityOnHand -= kv.Value;
                inv.LastUpdated = DateTime.UtcNow;
            }

            decimal linePrice = originalPrices.TryGetValue(kv.Key, out var keptPrice) ? keptPrice : prod.UnitPrice;
            newTotal += linePrice * kv.Value;
        }

        if (newTotal < order.PaidAmount)
        {
            return BadRequest(new
            {
                message = $"Updated order total (₱{newTotal:N2}) cannot be less than already paid amount (₱{order.PaidAmount:N2}). Edit payment first."
            });
        }

        // Keep the stock ledger in step with the stock this edit changed (old quantity minus new quantity).
        foreach (var pid in allProdIds)
        {
            decimal oldQty = order.Items.Where(i => i.ProductId == pid).Sum(i => i.Quantity);
            decimal newQty = requestedByProduct.TryGetValue(pid, out var requestedQty) ? requestedQty : 0m;
            decimal change = oldQty - newQty;
            if (change == 0 || !inventories.TryGetValue(pid, out var ledgerInv)) continue;

            decimal ledgerPrice = originalPrices.TryGetValue(pid, out var oldPrice)
                ? oldPrice
                : (products.TryGetValue(pid, out var ledgerProduct) ? ledgerProduct.UnitPrice : 0m);

            db.StockTransactions.Add(new StockTransaction
            {
                ProductId = pid,
                TransactionType = "Order Edit",
                ReferenceNumber = order.OrderNumber,
                QuantityChange = change,
                BalanceAfter = ledgerInv.QuantityOnHand,
                UnitCost = ledgerPrice,
                Notes = "Order edited",
                TransactionDate = DateTime.UtcNow
            });
        }

        db.OrderItems.RemoveRange(order.Items);
        order.Items.Clear();

        foreach (var kv in requestedByProduct)
        {
            var prod = products[kv.Key];
            decimal linePrice = originalPrices.TryGetValue(kv.Key, out var keptPrice) ? keptPrice : prod.UnitPrice;
            order.Items.Add(new OrderItem
            {
                ProductId = kv.Key,
                Quantity = kv.Value,
                UnitPrice = linePrice,
                LineTotal = linePrice * kv.Value
            });
        }

        var (vatable, vat) = ComputePhVat(newTotal);
        order.CustomerId = req.CustomerId;
        // Keep the order's branch unless a different one is explicitly given (an edit must never wipe it).
        if (req.BranchId.HasValue) order.BranchId = req.BranchId;
        order.TotalAmount = newTotal;
        order.VatableSales = vatable;
        order.VatAmount = vat;
        order.PaymentStatus = order.PaidAmount >= newTotal ? "Paid" : (order.PaidAmount > 0 ? "Partial" : "Unpaid");

        await db.SaveChangesAsync();
        return Ok(new
        {
            order.OrderId,
            order.OrderNumber,
            order.TotalAmount,
            order.VatableSales,
            order.VatAmount,
            order.PaidAmount,
            order.PaymentStatus
        });
    }

    [HttpPut("{orderId:int}/payments/{paymentId:int}")]
    public async Task<IActionResult> UpdatePayment(int companyId, int orderId, int paymentId, [FromBody] UpdatePaymentRequest req)
    {
        if (req.Amount <= 0)
            return BadRequest(new { message = "Payment amount must be greater than zero." });

        await using var db = await _factory.CreateDbContextAsync(companyId);
        var order = await db.Orders
            .Include(o => o.Payments)
            .FirstOrDefaultAsync(o => o.OrderId == orderId);

        if (order is null) return NotFound(new { message = "Order not found." });
        if (!order.IsActive || string.Equals(order.OrderStatus, "Cancelled", StringComparison.OrdinalIgnoreCase))
            return BadRequest(new { message = "Cannot edit payments on a cancelled or archived order." });

        var payment = order.Payments.FirstOrDefault(p => p.PaymentId == paymentId);
        if (payment is null) return NotFound(new { message = "Payment record not found." });

        decimal otherPayments = order.Payments.Where(p => p.PaymentId != paymentId).Sum(p => p.Amount);
        if (otherPayments + req.Amount > order.TotalAmount)
        {
            return BadRequest(new
            {
                message = $"Total paid (₱{otherPayments + req.Amount:N2}) cannot exceed order total (₱{order.TotalAmount:N2})."
            });
        }

        payment.Amount = req.Amount;
        payment.PaymentMethod = string.IsNullOrWhiteSpace(req.PaymentMethod) ? "Cash" : req.PaymentMethod.Trim();
        payment.ReferenceNumber = req.ReferenceNumber?.Trim() ?? string.Empty;

        order.PaidAmount = otherPayments + req.Amount;
        order.PaymentStatus = order.PaidAmount >= order.TotalAmount ? "Paid" : (order.PaidAmount > 0 ? "Partial" : "Unpaid");

        await db.SaveChangesAsync();
        return Ok(new
        {
            payment.PaymentId,
            order.OrderId,
            order.OrderNumber,
            order.TotalAmount,
            order.PaidAmount,
            Balance = order.TotalAmount - order.PaidAmount,
            order.PaymentStatus
        });
    }
}