using ERP.api.Dtos;
using ERP.api.Services;
using ERP.domain.entities;
using ERP.infrastructure.services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ERP.api.Controllers;

[ApiController]
[Route("tenant/{companyId:int}/branches")]
public class BranchesController : ControllerBase
{
    private readonly ITenantDbContextFactory _factory;

    public BranchesController(ITenantDbContextFactory factory) => _factory = factory;

    [HttpGet]
    public async Task<IActionResult> GetAll(int companyId, [FromQuery] bool includeArchived = false)
    {
        await using var db = await _factory.CreateDbContextAsync(companyId);
        var query = db.Branches.AsNoTracking().AsQueryable();
        if (!includeArchived) query = query.Where(b => b.IsActive);

        return Ok(await query.OrderBy(b => b.BranchName).ToListAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Create(int companyId, [FromBody] CreateBranchRequest req)
    {
        await using var db = await _factory.CreateDbContextAsync(companyId);

        bool auto = string.IsNullOrWhiteSpace(req.BranchCode);
        if (!auto && await db.Branches.AnyAsync(b => b.BranchCode == req.BranchCode!.Trim()))
            return Conflict(new { message = $"BranchCode '{req.BranchCode}' already exists." });

        var branch = new Branch
        {
            BranchCode = auto ? CodeGenerator.Temp() : req.BranchCode!.Trim(),
            BranchName = req.BranchName.Trim(),
            Address = req.Address.Trim(),
            ContactNumber = req.ContactNumber.Trim(),
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        db.Branches.Add(branch);
        await db.SaveChangesAsync();

        if (auto)
        {
            branch.BranchCode = CodeGenerator.Format("BRN", branch.BranchId);
            await db.SaveChangesAsync();
        }

        return Created($"/tenant/{companyId}/branches/{branch.BranchId}", branch);
    }

    [HttpPut("{branchId:int}/archive")]
    public async Task<IActionResult> Archive(int companyId, int branchId)
    {
        await using var db = await _factory.CreateDbContextAsync(companyId);
        var branch = await db.Branches.FirstOrDefaultAsync(b => b.BranchId == branchId);
        if (branch is null) return NotFound();
        branch.IsActive = false;
        branch.ArchivedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return Ok(branch);
    }

    [HttpPut("{branchId:int}/restore")]
    public async Task<IActionResult> Restore(int companyId, int branchId)
    {
        await using var db = await _factory.CreateDbContextAsync(companyId);
        var branch = await db.Branches.FirstOrDefaultAsync(b => b.BranchId == branchId);
        if (branch is null) return NotFound();
        branch.IsActive = true;
        branch.ArchivedAt = null;
        await db.SaveChangesAsync();
        return Ok(branch);
    }
}