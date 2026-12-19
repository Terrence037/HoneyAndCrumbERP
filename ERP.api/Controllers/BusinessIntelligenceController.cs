using ERP.api.Security;
using ERP.infrastructure.data;
using ERP.infrastructure.services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ERP.api.Controllers;

[ApiController]
[Route("bi")]
public class BusinessIntelligenceController : ControllerBase
{
    private readonly MasterErpDbContext _masterDb;
    private readonly ITenantDbContextFactory _factory;

    public BusinessIntelligenceController(MasterErpDbContext masterDb, ITenantDbContextFactory factory)
    {
        _masterDb = masterDb;
        _factory = factory;
    }

    [RequireAccess(Roles = "SuperAdmin")]
    [HttpGet("platform")]
    public async Task<IActionResult> GetPlatformBi()
    {
        var companies = await _masterDb.Companies.AsNoTracking().ToListAsync();
        var userCount = await _masterDb.Users.CountAsync(u => u.IsActive);
        var deviceCount = await _masterDb.Devices.CountAsync(d => d.IsActive);

        var planBreakdown = new[] { "Micro", "Small", "Medium" }
            .Select(plan => new
            {
                Plan = plan,
                Count = companies.Count(c => c.IsActive && string.Equals(c.SubscriptionPlan, plan, StringComparison.OrdinalIgnoreCase))
            })
            .ToList();

        return Ok(new
        {
            totalClients = companies.Count,
            activeClients = companies.Count(c => c.IsActive),
            totalUsers = userCount,
            totalDevices = deviceCount,
            planBreakdown
        });
    }

    [HttpGet("tenant/{companyId:int}")]
    public async Task<IActionResult> GetTenantBi(int companyId)
    {
        await using var db = await _factory.CreateDbContextAsync(companyId);

        var products = await db.Products.AsNoTracking().Include(p => p.Category).Where(p => p.IsActive).ToListAsync();
        var customerCount = await db.Customers.CountAsync(c => c.IsActive);
        var supplierCount = await db.Suppliers.CountAsync(s => s.IsActive);

        var categories = products
            .GroupBy(p => p.Category != null ? p.Category.CategoryName : "Uncategorized")
            .Select(g => new
            {
                Category = g.Key,
                ProductCount = g.Count(),
                AvgPrice = g.Average(x => x.UnitPrice)
            })
            .OrderByDescending(x => x.ProductCount)
            .ToList();

        return Ok(new
        {
            productCount = products.Count,
            customerCount,
            supplierCount,
            avgProductPrice = products.Count > 0 ? products.Average(p => p.UnitPrice) : 0m,
            categories
        });
    }
}