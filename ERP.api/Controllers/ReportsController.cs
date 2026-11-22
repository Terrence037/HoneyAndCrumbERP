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
        var totalSales = await db.Payments.SumAsync(p => (decimal?)p.Amount) ?? 0m;
        var activeOrders = await db.Orders.CountAsync(o => o.OrderStatus != "Completed" && o.OrderStatus != "Cancelled");
        var productCount = await db.Products.CountAsync();
        var customerCount = await db.Customers.CountAsync();

        return Ok(new { totalSales, activeOrders, productCount, customerCount });
    }

    [HttpGet("financials")]
    public async Task<IActionResult> GetFinancials(int companyId, [FromQuery] DateTime? from, [FromQuery] DateTime? to)
    {
        await using var db = await _factory.CreateDbContextAsync(companyId);

        var paymentsQuery = db.Payments.AsNoTracking().AsQueryable();
        var payrollQuery = db.PayrollRecords.AsNoTracking().Where(p => p.Status == "Paid");

        if (from.HasValue)
        {
            paymentsQuery = paymentsQuery.Where(p => p.PaymentDate >= from.Value.Date);
            payrollQuery = payrollQuery.Where(p => p.CreatedAt >= from.Value.Date);
        }
        if (to.HasValue)
        {
            var end = to.Value.Date.AddDays(1);
            paymentsQuery = paymentsQuery.Where(p => p.PaymentDate < end);
            payrollQuery = payrollQuery.Where(p => p.CreatedAt < end);
        }

        var revenue = await paymentsQuery.SumAsync(p => (decimal?)p.Amount) ?? 0m;
        var payrollExpense = await payrollQuery.SumAsync(p => (decimal?)p.NetPay) ?? 0m;
        var accountsReceivable = await db.Orders
            .Where(o => o.PaymentStatus != "Paid" && o.OrderStatus != "Cancelled")
            .SumAsync(o => (decimal?)(o.TotalAmount - o.PaidAmount)) ?? 0m;

        return Ok(new
        {
            totalRevenue = revenue,
            payrollExpense,
            netOperatingIncome = revenue - payrollExpense,
            accountsReceivable
        });
    }
}