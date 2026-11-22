using ERP.api.Dtos;
using ERP.api.Services;
using ERP.domain.entities;
using ERP.infrastructure.services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ERP.api.Controllers;

[ApiController]
[Route("tenant/{companyId:int}/categories")]
public class CategoriesController : ControllerBase
{
    private readonly ITenantDbContextFactory _factory;

    public CategoriesController(ITenantDbContextFactory factory) => _factory = factory;

    [HttpGet]
    public async Task<IActionResult> GetAll(int companyId, [FromQuery] bool includeArchived = false)
    {
        await using var db = await _factory.CreateDbContextAsync(companyId);
        var query = db.Categories.AsNoTracking().AsQueryable();
        if (!includeArchived) query = query.Where(c => c.IsActive);

        return Ok(await query.OrderBy(c => c.CategoryName).ToListAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Create(int companyId, [FromBody] CreateCategoryRequest req)
    {
        await using var db = await _factory.CreateDbContextAsync(companyId);

        if (await db.Categories.AnyAsync(c => c.CategoryName == req.CategoryName.Trim()))
            return Conflict(new { message = $"Category '{req.CategoryName}' already exists." });

        bool auto = string.IsNullOrWhiteSpace(req.CategoryCode);
        var cat = new Category
        {
            CategoryCode = auto ? CodeGenerator.Temp() : req.CategoryCode!.Trim(),
            CategoryName = req.CategoryName.Trim(),
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        db.Categories.Add(cat);
        await db.SaveChangesAsync();

        if (auto)
        {
            cat.CategoryCode = CodeGenerator.Format("CAT", cat.CategoryId);
            await db.SaveChangesAsync();
        }

        return Created($"/tenant/{companyId}/categories/{cat.CategoryId}", cat);
    }

    [HttpPut("{categoryId:int}/archive")]
    public async Task<IActionResult> Archive(int companyId, int categoryId)
    {
        await using var db = await _factory.CreateDbContextAsync(companyId);
        var cat = await db.Categories.FirstOrDefaultAsync(c => c.CategoryId == categoryId);
        if (cat is null) return NotFound();
        cat.IsActive = false;
        cat.ArchivedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return Ok(cat);
    }

    [HttpPut("{categoryId:int}/restore")]
    public async Task<IActionResult> Restore(int companyId, int categoryId)
    {
        await using var db = await _factory.CreateDbContextAsync(companyId);
        var cat = await db.Categories.FirstOrDefaultAsync(c => c.CategoryId == categoryId);
        if (cat is null) return NotFound();
        cat.IsActive = true;
        cat.ArchivedAt = null;
        await db.SaveChangesAsync();
        return Ok(cat);
    }
}