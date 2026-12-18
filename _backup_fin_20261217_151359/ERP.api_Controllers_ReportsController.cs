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

    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard(int companyId)
    {
        await using var db = await _factory.CreateDbContextAsync(companyId);
        var totalSales = await db.Payments
            .Where(p => p.Order.IsActive && p.Order.OrderStatus != "Cancelled")
            .SumAsync(p => (decimal?)p.Amount) ?? 0m;
        var activeOrders = await db.Orders.CountAsync(o => o.IsActive && o.OrderStatus != "Completed" && o.OrderStatus != "Cancelled");
        var productCount = await db.Products.CountAsync(p => p.IsActive);
        var customerCount = await db.Customers.CountAsync(c => c.IsActive);

        return Ok(new { totalSales, activeOrders, productCount, customerCount });
    }

    [HttpGet("financials")]
    public async Task<IActionResult> GetFinancials(int companyId, [FromQuery] DateTime? from, [FromQuery] DateTime? to)
    {
        await using var db = await _factory.CreateDbContextAsync(companyId);

        var paymentsQuery = db.Payments.AsNoTracking()
            .Where(p => p.Order.IsActive && p.Order.OrderStatus != "Cancelled");
        var payrollQuery = db.PayrollRecords.AsNoTracking().Where(p => p.IsActive && p.Status == "Paid");

        if (from.HasValue)
        {
            var fromUtc = from.Value.Kind == DateTimeKind.Utc ? from.Value : from.Value.ToUniversalTime();
            paymentsQuery = paymentsQuery.Where(p => p.PaymentDate >= fromUtc);
            payrollQuery = payrollQuery.Where(p => p.CreatedAt >= fromUtc);
        }
        if (to.HasValue)
        {
            var toUtc = to.Value.Kind == DateTimeKind.Utc ? to.Value : to.Value.ToUniversalTime();
            paymentsQuery = paymentsQuery.Where(p => p.PaymentDate < toUtc);
            payrollQuery = payrollQuery.Where(p => p.CreatedAt < toUtc);
        }

        var grossCollections = await paymentsQuery.SumAsync(p => (decimal?)p.Amount) ?? 0m;
        var netSalesExclVat = Math.Round(grossCollections / 1.12m, 2, MidpointRounding.AwayFromZero);
        var outputVat = grossCollections - netSalesExclVat;
        var payrollExpense = await payrollQuery.SumAsync(p => (decimal?)p.NetPay) ?? 0m;
        var accountsReceivable = await db.Orders
            .Where(o => o.IsActive && o.PaymentStatus != "Paid" && o.OrderStatus != "Cancelled")
            .SumAsync(o => (decimal?)(o.TotalAmount - o.PaidAmount)) ?? 0m;

        return Ok(new
        {
            grossCollections,
            netSalesExclVat,
            outputVat,
            payrollExpense,
            netOperatingIncome = netSalesExclVat - payrollExpense,
            accountsReceivable
        });
    }
}