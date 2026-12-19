using ERP.api.Dtos;
using ERP.domain.entities;
using ERP.infrastructure.data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ERP.api.Controllers;

[ApiController]
[Route("companies/{companyId:int}/subscription-store")]
public class SubscriptionsController : ControllerBase
{
    private readonly MasterErpDbContext _masterDb;

    public SubscriptionsController(MasterErpDbContext masterDb) => _masterDb = masterDb;

    private static readonly Dictionary<string, decimal> PlanPrices = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Micro"] = 999.00m,
        ["Small"] = 2499.00m,
        ["Medium"] = 4499.00m
    };

    private static readonly Dictionary<string, decimal> AddOnPrices = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Dashboard"] = 350.00m,
        ["Business intelligence"] = 450.00m,
        ["Supply chain"] = 400.00m,
        ["Payroll"] = 500.00m,
        ["Financial statements"] = 450.00m,
        ["Human resource"] = 550.00m,
        ["Branching"] = 600.00m
    };

    private static HashSet<string> PlanBaseModules(string plan)
    {
        var micro = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Sales", "Record payment", "Track order status", "Operational reports",
            "Customers", "Menu", "Ingredients", "Staff & Permissions"
        };
        if (string.Equals(plan, "Micro", StringComparison.OrdinalIgnoreCase)) return micro;

        var small = new HashSet<string>(micro, StringComparer.OrdinalIgnoreCase)
        {
            "Dashboard", "Business intelligence", "Supply chain", "Payroll", "Financial statements"
        };
        if (string.Equals(plan, "Small", StringComparison.OrdinalIgnoreCase)) return small;

        return new HashSet<string>(small, StringComparer.OrdinalIgnoreCase)
        {
            "Human resource", "Branching"
        };
    }

    [HttpGet]
    public async Task<IActionResult> GetStore(int companyId)
    {
        var company = await _masterDb.Companies.AsNoTracking().FirstOrDefaultAsync(c => c.CompanyId == companyId);
        if (company is null) return NotFound();

        var activeAddOns = await _masterDb.CompanyAddOns
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId)
            .Select(a => a.ModuleName)
            .ToListAsync();

        var history = await _masterDb.SubscriptionPayments
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId)
            .OrderByDescending(p => p.PaidAt)
            .ToListAsync();

        var catalog = AddOnPrices.Select(kv => new
        {
            ModuleName = kv.Key,
            MonthlyPrice = kv.Value
        }).ToList();

        return Ok(new
        {
            currentPlan = company.SubscriptionPlan,
            activeAddOns,
            addOnCatalog = catalog,
            paymentHistory = history
        });
    }

    [HttpPost("purchase")]
    public async Task<IActionResult> Purchase(int companyId, [FromBody] PurchaseSubscriptionRequest req)
    {
        var company = await _masterDb.Companies.FirstOrDefaultAsync(c => c.CompanyId == companyId);
        if (company is null) return NotFound(new { message = "Company not found." });

        var requestedPlanName = req.PlanName?.Trim() ?? "";
        if (!PlanPrices.TryGetValue(requestedPlanName, out decimal basePrice))
            return BadRequest(new { message = "Invalid plan. Choose Micro, Small, or Medium." });

        var canonicalPlan = PlanPrices.Keys.First(k => k.Equals(requestedPlanName, StringComparison.OrdinalIgnoreCase));
        var includedModules = PlanBaseModules(canonicalPlan);

        // Only charge for valid add-ons NOT already included in the chosen base plan
        var selectedAddOns = (req.AddOnModules ?? new List<string>())
            .Select(m => m.Trim())
            .Where(m => AddOnPrices.ContainsKey(m) && !includedModules.Contains(m))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        decimal addOnsCost = selectedAddOns.Sum(m => AddOnPrices[m]);
        decimal total = basePrice + addOnsCost;

        company.SubscriptionPlan = canonicalPlan;

        var existingAddOns = await _masterDb.CompanyAddOns.Where(a => a.CompanyId == companyId).ToListAsync();
        _masterDb.CompanyAddOns.RemoveRange(existingAddOns);

        foreach (var mod in selectedAddOns)
        {
            var canonicalMod = AddOnPrices.Keys.First(k => k.Equals(mod, StringComparison.OrdinalIgnoreCase));
            _masterDb.CompanyAddOns.Add(new CompanyAddOn
            {
                CompanyId = companyId,
                ModuleName = canonicalMod,
                MonthlyPrice = AddOnPrices[canonicalMod],
                AddedAt = DateTime.UtcNow
            });
        }

        var payment = new SubscriptionPayment
        {
            CompanyId = companyId,
            PlanName = canonicalPlan,
            AddOnModules = selectedAddOns.Count == 0 ? "(None)" : string.Join(", ", selectedAddOns),
            BasePlanPrice = basePrice,
            AddOnsPrice = addOnsCost,
            TotalAmount = total,
            PaymentMethod = string.IsNullOrWhiteSpace(req.PaymentMethod) ? "GCash" : req.PaymentMethod.Trim(),
            ReferenceNumber = req.ReferenceNumber?.Trim() ?? string.Empty,
            PaidAt = DateTime.UtcNow
        };
        _masterDb.SubscriptionPayments.Add(payment);

        await _masterDb.SaveChangesAsync();

        return Ok(new
        {
            subscriptionPlan = canonicalPlan,
            addOnModules = selectedAddOns,
            basePlanPrice = basePrice,
            addOnsPrice = addOnsCost,
            totalAmount = total,
            payment
        });
    }
}