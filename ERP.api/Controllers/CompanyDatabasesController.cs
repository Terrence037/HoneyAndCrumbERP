using ERP.api.Security;
using ERP.api.Dtos;
using ERP.domain.entities;
using ERP.infrastructure.data;
using ERP.infrastructure.services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ERP.api.Controllers;

[ApiController]
[RequireAccess(Roles = "SuperAdmin")]
public class CompanyDatabasesController : ControllerBase
{
    private readonly MasterErpDbContext _masterDb;
    private readonly ITenantDbContextFactory _tenantFactory;

    public CompanyDatabasesController(MasterErpDbContext masterDb, ITenantDbContextFactory tenantFactory)
    {
        _masterDb = masterDb;
        _tenantFactory = tenantFactory;
    }

    [HttpPost("company-databases")]
    public async Task<IActionResult> Create([FromBody] CreateCompanyDatabaseRequest req)
    {
        if (!await _masterDb.Companies.AnyAsync(c => c.CompanyId == req.CompanyId))
            return NotFound(new { message = $"Company {req.CompanyId} not found." });

        var companyDb = new CompanyDatabase
        {
            CompanyId = req.CompanyId,
            ServerName = req.ServerName.Trim(),
            DatabaseName = req.DatabaseName.Trim(),
            CredentialKey = req.CredentialKey.Trim(),
            IsActive = true
        };
        _masterDb.CompanyDatabases.Add(companyDb);
        await _masterDb.SaveChangesAsync();
        return Created($"/company-databases/{companyDb.CompanyDatabaseId}", companyDb);
    }

    [HttpGet("test-tenant/{companyId:int}")]
    public async Task<IActionResult> TestTenant(int companyId)
    {
        try
        {
            await using var db = await _tenantFactory.CreateDbContextAsync(companyId);
            var productCount = await db.Products.CountAsync(p => p.IsActive);
            return Ok(new { companyId, productCount });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message, inner = ex.InnerException?.Message });
        }
    }

    [HttpPost("company-databases/migrate-all")]
    public async Task<IActionResult> MigrateAll()
    {
        try
        {
            var companyIds = await _masterDb.CompanyDatabases
                .AsNoTracking()
                .Where(cd => cd.IsActive && cd.Company.IsActive)
                .Select(cd => cd.CompanyId)
                .Distinct()
                .ToListAsync();

            var migrated = new List<int>();
            foreach (var companyId in companyIds)
            {
                await using var db = await _tenantFactory.CreateDbContextAsync(companyId);
                await db.Database.MigrateAsync();
                migrated.Add(companyId);
            }

            return Ok(new { migratedCompanyIds = migrated });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message, inner = ex.InnerException?.Message });
        }
    }
}