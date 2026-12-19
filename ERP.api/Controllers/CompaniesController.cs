using ERP.api.Security;
using ERP.api.Dtos;
using ERP.api.Services;
using ERP.domain.entities;
using ERP.infrastructure.data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ERP.api.Controllers;

[ApiController]
[Route("companies")]
[RequireAccess(Roles = "SuperAdmin")]
public class CompaniesController : ControllerBase
{
    private readonly MasterErpDbContext _masterDb;

    public CompaniesController(MasterErpDbContext masterDb) => _masterDb = masterDb;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] bool includeArchived = false)
    {
        var query = _masterDb.Companies.AsNoTracking().AsQueryable();
        if (!includeArchived) query = query.Where(c => c.IsActive);

        var list = await query
            .OrderBy(c => c.CompanyId)
            .Select(c => new
            {
                c.CompanyId,
                c.CompanyCode,
                c.CompanyName,
                c.SubscriptionPlan,
                c.IsActive,
                c.ArchivedAt,
                c.CreatedAt,
                DatabaseName = _masterDb.CompanyDatabases
                    .Where(db => db.CompanyId == c.CompanyId && db.IsActive)
                    .Select(db => db.DatabaseName)
                    .FirstOrDefault() ?? "(not linked)",
                CredentialKey = _masterDb.CompanyDatabases
                    .Where(db => db.CompanyId == c.CompanyId && db.IsActive)
                    .Select(db => db.CredentialKey)
                    .FirstOrDefault() ?? ""
            })
            .ToListAsync();

        return Ok(list);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCompanyRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.CompanyName))
            return BadRequest(new { message = "Company name is required." });

        bool auto = string.IsNullOrWhiteSpace(req.CompanyCode);
        if (!auto && await _masterDb.Companies.AnyAsync(c => c.CompanyCode == req.CompanyCode!.Trim()))
            return Conflict(new { message = $"CompanyCode '{req.CompanyCode}' already exists." });

        var requestedPlan = string.IsNullOrWhiteSpace(req.SubscriptionPlan) ? "Micro" : req.SubscriptionPlan.Trim();
        var plan = new[] { "Micro", "Small", "Medium" }
            .FirstOrDefault(p => p.Equals(requestedPlan, StringComparison.OrdinalIgnoreCase));
        if (plan is null)
            return BadRequest(new { message = "Plan must be Micro, Small, or Medium." });

        var company = new Company
        {
            CompanyCode = auto ? CodeGenerator.Temp() : req.CompanyCode!.Trim(),
            CompanyName = req.CompanyName.Trim(),
            SubscriptionPlan = plan,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _masterDb.Companies.Add(company);
        await _masterDb.SaveChangesAsync();

        if (auto)
        {
            company.CompanyCode = CodeGenerator.Format("COMP", company.CompanyId);
            await _masterDb.SaveChangesAsync();
        }

        return Created($"/companies/{company.CompanyId}", company);
    }

    [HttpPut("{companyId:int}/subscription")]
    public async Task<IActionResult> UpdateSubscription(int companyId, [FromBody] UpdateSubscriptionRequest req)
    {
        var company = await _masterDb.Companies.FirstOrDefaultAsync(c => c.CompanyId == companyId);
        if (company is null) return NotFound();

        var allowed = new[] { "Micro", "Small", "Medium" };
        if (!allowed.Contains(req.SubscriptionPlan, StringComparer.OrdinalIgnoreCase))
            return BadRequest(new { message = "Plan must be Micro, Small, or Medium." });

        company.SubscriptionPlan = allowed.First(p => p.Equals(req.SubscriptionPlan, StringComparison.OrdinalIgnoreCase));
        company.IsActive = req.IsActive;
        company.ArchivedAt = req.IsActive ? null : (company.ArchivedAt ?? DateTime.UtcNow);
        await _masterDb.SaveChangesAsync();
        return Ok(company);
    }

    [HttpPut("{companyId:int}/archive")]
    public async Task<IActionResult> Archive(int companyId)
    {
        var company = await _masterDb.Companies.FirstOrDefaultAsync(c => c.CompanyId == companyId);
        if (company is null) return NotFound();

        company.IsActive = false;
        company.ArchivedAt = DateTime.UtcNow;
        await _masterDb.SaveChangesAsync();
        return Ok(company);
    }

    [HttpPut("{companyId:int}/restore")]
    public async Task<IActionResult> Restore(int companyId)
    {
        var company = await _masterDb.Companies.FirstOrDefaultAsync(c => c.CompanyId == companyId);
        if (company is null) return NotFound();

        company.IsActive = true;
        company.ArchivedAt = null;
        await _masterDb.SaveChangesAsync();
        return Ok(company);
    }
}