using ERP.infrastructure.services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ERP.api.Controllers;

[ApiController]
[Route("tenant/{companyId:int}/reports")]
public class ReportsController : ControllerBase
{
    private readonly ITenantDbContextFactory _factory;

    public ReportsController(ITenantDbContextFactory factory) => _factory = factory;

    private static (decimal vatable, decimal vat) ComputePhVat(decimal vatInclusiveTotal)
    {
        var vatable = Math.Round(vatInclusiveTotal / 1.12m, 2, MidpointRounding.AwayFromZero);
        return (vatable, vatInclusiveTotal - vatable);
    }

    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard(int companyId)
    {
        await using var db = await _factory.CreateDbContextAsync(companyId);
        var totalSales = await db.Payments
            .Where(p => p.Order.IsActive && p.Order.OrderStatus != "Cancelled")
            .SumAsync(p => (decimal?)p.Amount) ?? 0m;
        var activeOrders = await db.Orders.CountAsync(o => o.IsActive && o.OrderStatus != "Completed" && o.OrderStatus != "Cancelled");
        var productCount = await db.Products.CountAsync(p => p.IsActive && p.ItemType == "Menu");
        var customerCount = await db.Customers.CountAsync(c => c.IsActive);

        return Ok(new { totalSales, activeOrders, productCount, customerCount });
    }

    [HttpGet("branch-sales")]
    public async Task<IActionResult> GetBranchSales(int companyId, [FromQuery] DateTime? from, [FromQuery] DateTime? to)
    {
        await using var db = await _factory.CreateDbContextAsync(companyId);

        var query = db.Orders.AsNoTracking()
            .Where(o => o.IsActive && o.OrderStatus != "Cancelled");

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

        var orders = await query
            .Select(o => new
            {
                BranchId = o.BranchId ?? 0,
                BranchName = o.Branch != null ? o.Branch.BranchName : "(Main Bakery)",
                o.TotalAmount,
                o.VatableSales,
                o.VatAmount,
                o.PaidAmount
            })
            .ToListAsync();

        var summary = orders
            .GroupBy(o => new { o.BranchId, o.BranchName })
            .Select(g =>
            {
                decimal gross = g.Sum(x => x.TotalAmount);
                decimal vatable = g.Sum(x => x.VatableSales == 0 && x.TotalAmount > 0 ? ComputePhVat(x.TotalAmount).vatable : x.VatableSales);
                decimal vat = gross - vatable;
                decimal collected = g.Sum(x => x.PaidAmount);
                return new
                {
                    g.Key.BranchId,
                    g.Key.BranchName,
                    OrderCount = g.Count(),
                    VatableSales = vatable,
                    VatAmount = vat,
                    GrossSales = gross,
                    CollectedAmount = collected,
                    Balance = gross - collected
                };
            })
            .OrderByDescending(x => x.GrossSales)
            .ToList();

        return Ok(summary);
    }

    [HttpGet("financials")]
    public async Task<IActionResult> GetFinancials(int companyId, [FromQuery] DateTime? from, [FromQuery] DateTime? to)
    {
        await using var db = await _factory.CreateDbContextAsync(companyId);

        var paymentsQuery = db.Payments.AsNoTracking()
            .Where(p => p.Order.IsActive && p.Order.OrderStatus != "Cancelled");
        var payrollQuery = db.PayrollRecords.AsNoTracking()
            .Where(p => p.IsActive && p.Status == "Paid");
        var poQuery = db.PurchaseOrders.AsNoTracking()
            .Where(po => po.IsActive && po.Status == "Received");
        var ordersQuery = db.Orders.AsNoTracking()
            .Where(o => o.IsActive && o.OrderStatus != "Cancelled");

        if (from.HasValue)
        {
            var fromUtc = from.Value.Kind == DateTimeKind.Utc ? from.Value : from.Value.ToUniversalTime();
            paymentsQuery = paymentsQuery.Where(p => p.PaymentDate >= fromUtc);
            payrollQuery = payrollQuery.Where(p => p.CreatedAt >= fromUtc);
            poQuery = poQuery.Where(po => po.OrderDate >= fromUtc);
            ordersQuery = ordersQuery.Where(o => o.OrderDate >= fromUtc);
        }
        if (to.HasValue)
        {
            var toUtc = to.Value.Kind == DateTimeKind.Utc ? to.Value : to.Value.ToUniversalTime();
            paymentsQuery = paymentsQuery.Where(p => p.PaymentDate < toUtc);
            payrollQuery = payrollQuery.Where(p => p.CreatedAt < toUtc);
            poQuery = poQuery.Where(po => po.OrderDate < toUtc);
            ordersQuery = ordersQuery.Where(o => o.OrderDate < toUtc);
        }

        var rawPayments = await paymentsQuery
            .OrderByDescending(p => p.PaymentDate)
            .Select(p => new
            {
                p.PaymentId,
                p.Order.OrderNumber,
                CustomerName = p.Order.Customer.CustomerName,
                p.PaymentMethod,
                p.ReferenceNumber,
                p.PaymentDate,
                p.Amount
            })
            .ToListAsync();

        var revenueItems = rawPayments.Select(p =>
        {
            var (vatable, vat) = ComputePhVat(p.Amount);
            return new
            {
                p.PaymentId,
                p.OrderNumber,
                p.CustomerName,
                p.PaymentMethod,
                p.ReferenceNumber,
                p.PaymentDate,
                VatableAmount = vatable,
                VatAmount = vat,
                p.Amount
            };
        }).ToList();

        var branchSalesItems = (await ordersQuery
            .Select(o => new
            {
                BranchName = o.Branch != null ? o.Branch.BranchName : "(Main Bakery)",
                o.TotalAmount,
                o.VatableSales,
                o.PaidAmount
            })
            .ToListAsync())
            .GroupBy(o => o.BranchName)
            .Select(g =>
            {
                decimal gross = g.Sum(x => x.TotalAmount);
                decimal vatable = g.Sum(x => x.VatableSales == 0 && x.TotalAmount > 0 ? ComputePhVat(x.TotalAmount).vatable : x.VatableSales);
                decimal vat = gross - vatable;
                decimal collected = g.Sum(x => x.PaidAmount);
                return new
                {
                    BranchName = g.Key,
                    OrderCount = g.Count(),
                    VatableSales = vatable,
                    VatAmount = vat,
                    GrossSales = gross,
                    CollectedAmount = collected,
                    Balance = gross - collected
                };
            })
            .OrderByDescending(x => x.GrossSales)
            .ToList();

        var payrollItems = await payrollQuery
            .OrderByDescending(p => p.CreatedAt)
            .Select(p => new
            {
                p.PayrollRecordId,
                EmployeeName = p.Employee.FullName,
                p.PayPeriod,
                p.GrossPay,
                p.Deductions,
                p.NetPay,
                p.CreatedAt
            })
            .ToListAsync();

        var procurementExpense = await poQuery.SumAsync(po => (decimal?)po.TotalCost) ?? 0m;

        var receivableItems = await db.Orders
            .AsNoTracking()
            .Where(o => o.IsActive && o.PaymentStatus != "Paid" && o.OrderStatus != "Cancelled")
            .OrderByDescending(o => o.OrderDate)
            .Select(o => new
            {
                o.OrderId,
                o.OrderNumber,
                CustomerName = o.Customer.CustomerName,
                o.OrderDate,
                o.TotalAmount,
                o.PaidAmount,
                Balance = o.TotalAmount - o.PaidAmount,
                o.PaymentStatus
            })
            .ToListAsync();

        var grossCollections = revenueItems.Sum(r => r.Amount);
        var netSalesExclVat = revenueItems.Sum(r => r.VatableAmount);
        var outputVat = grossCollections - netSalesExclVat;
        var payrollExpense = payrollItems.Sum(p => p.NetPay);
        var accountsReceivable = receivableItems.Sum(r => r.Balance);

        return Ok(new
        {
            grossCollections,
            netSalesExclVat,
            outputVat,
            payrollExpense,
            procurementExpense,
            netOperatingIncome = netSalesExclVat - payrollExpense - procurementExpense,
            accountsReceivable,
            cashTotal = revenueItems.Where(r => r.PaymentMethod == "Cash").Sum(r => r.Amount),
            gcashTotal = revenueItems.Where(r => r.PaymentMethod == "GCash").Sum(r => r.Amount),
            cardTotal = revenueItems.Where(r => r.PaymentMethod == "Card").Sum(r => r.Amount),
            revenueItems,
            branchSalesItems,
            payrollItems,
            receivableItems
        });
    }
}