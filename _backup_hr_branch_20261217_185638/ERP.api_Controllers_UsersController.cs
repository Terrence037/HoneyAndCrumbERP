using ERP.api.Dtos;
using ERP.domain.entities;
using ERP.infrastructure.data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ERP.api.Controllers;

[ApiController]
[Route("tenant/{companyId:int}/users")]
public class UsersController : ControllerBase
{
    private readonly MasterErpDbContext _masterDb;
    private readonly UserManager<ApplicationUser> _userManager;

    public UsersController(MasterErpDbContext masterDb, UserManager<ApplicationUser> userManager)
    {
        _masterDb = masterDb;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(int companyId, [FromQuery] bool includeArchived = false)
    {
        var query = _masterDb.Users.AsNoTracking().Where(u => u.CompanyId == companyId);
        if (!includeArchived) query = query.Where(u => u.IsActive);

        var users = await query
            .OrderBy(u => u.Role)
            .ThenBy(u => u.UserName)
            .Select(u => new
            {
                u.Id,
                u.UserName,
                u.FullName,
                u.Role,
                u.OverridePin,
                Permissions = u.UserPermissions.Select(p => p.ModuleName).ToList(),
                u.IsActive,
                u.ArchivedAt
            })
            .ToListAsync();

        return Ok(users);
    }

    [HttpPost]
    public async Task<IActionResult> Create(int companyId, [FromBody] CreateStaffRequest req)
    {
        var company = await _masterDb.Companies.AsNoTracking().FirstOrDefaultAsync(c => c.CompanyId == companyId);
        if (company is null)
            return NotFound(new { message = $"Company {companyId} not found." });

        if (await _userManager.FindByNameAsync(req.Username.Trim()) is not null)
            return Conflict(new { message = $"Username '{req.Username}' is already taken." });

        var role = req.Role == "Owner" ? "Owner" : (req.Role == "Manager" ? "Manager" : "Staff");
        var user = new ApplicationUser
        {
            UserName = req.Username.Trim(),
            CompanyId = companyId,
            FullName = req.FullName.Trim(),
            Role = role,
            OverridePin = (role == "Owner" || role == "Manager") ? (req.OverridePin?.Trim() ?? string.Empty) : string.Empty,
            IsActive = true
        };

        var result = await _userManager.CreateAsync(user, req.Password);
        if (!result.Succeeded)
            return BadRequest(new { message = string.Join("; ", result.Errors.Select(e => e.Description)) });

        var allowedPlanModules = AllowedModulesForPlan(company.SubscriptionPlan); foreach (var addon in await _masterDb.CompanyAddOns.Where(a => a.CompanyId == companyId).Select(a => a.ModuleName).ToListAsync()) allowedPlanModules.Add(addon);
        var validPermissions = (req.Permissions ?? new List<string>())
            .Where(m => allowedPlanModules.Contains(m.Trim()))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        foreach (var mod in validPermissions)
        {
            _masterDb.UserPermissions.Add(new UserPermission { UserId = user.Id, ModuleName = mod.Trim() });
        }
        await _masterDb.SaveChangesAsync();

        return Created($"/tenant/{companyId}/users/{user.Id}", new
        {
            user.Id,
            user.UserName,
            user.FullName,
            user.Role,
            user.OverridePin,
            Permissions = validPermissions,
            user.IsActive
        });
    }

    [HttpPut("{userId}/permissions")]
    public async Task<IActionResult> UpdatePermissions(int companyId, string userId, [FromBody] UpdatePermissionsRequest req)
    {
        var company = await _masterDb.Companies.AsNoTracking().FirstOrDefaultAsync(c => c.CompanyId == companyId);
        if (company is null)
            return NotFound(new { message = $"Company {companyId} not found." });

        var user = await _masterDb.Users
            .Include(u => u.UserPermissions)
            .FirstOrDefaultAsync(u => u.Id == userId && u.CompanyId == companyId);
        if (user is null) return NotFound();

        if (!string.Equals(user.Role, "Owner", StringComparison.OrdinalIgnoreCase))
            user.Role = req.Role == "Manager" ? "Manager" : "Staff";

        if (req.OverridePin != null)
        {
            user.OverridePin = (user.Role == "Owner" || user.Role == "Manager")
                ? req.OverridePin.Trim()
                : string.Empty;
        }

        user.IsActive = req.IsActive;
        user.ArchivedAt = req.IsActive ? null : (user.ArchivedAt ?? DateTime.UtcNow);

        var allowedPlanModules = AllowedModulesForPlan(company.SubscriptionPlan); foreach (var addon in await _masterDb.CompanyAddOns.Where(a => a.CompanyId == companyId).Select(a => a.ModuleName).ToListAsync()) allowedPlanModules.Add(addon);
        var validPermissions = (req.Permissions ?? new List<string>())
            .Where(m => allowedPlanModules.Contains(m.Trim()))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        _masterDb.UserPermissions.RemoveRange(user.UserPermissions);
        foreach (var mod in validPermissions)
        {
            _masterDb.UserPermissions.Add(new UserPermission { UserId = user.Id, ModuleName = mod.Trim() });
        }

        await _masterDb.SaveChangesAsync();
        return Ok(new
        {
            user.Id,
            user.UserName,
            user.Role,
            user.OverridePin,
            Permissions = validPermissions,
            user.IsActive
        });
    }

    [HttpPut("{userId}/archive")]
    public async Task<IActionResult> Archive(int companyId, string userId)
    {
        var user = await _masterDb.Users.FirstOrDefaultAsync(u => u.Id == userId && u.CompanyId == companyId);
        if (user is null) return NotFound();
        user.IsActive = false;
        user.ArchivedAt = DateTime.UtcNow;
        await _masterDb.SaveChangesAsync();
        return Ok(new { user.Id, user.IsActive, user.ArchivedAt });
    }

    [HttpPut("{userId}/restore")]
    public async Task<IActionResult> Restore(int companyId, string userId)
    {
        var user = await _masterDb.Users.FirstOrDefaultAsync(u => u.Id == userId && u.CompanyId == companyId);
        if (user is null) return NotFound();
        user.IsActive = true;
        user.ArchivedAt = null;
        await _masterDb.SaveChangesAsync();
        return Ok(new { user.Id, user.IsActive, user.ArchivedAt });
    }

    private static HashSet<string> AllowedModulesForPlan(string plan)
    {
        var micro = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Sales", "Record payment", "Track order status", "Operational reports",
            "Customers", "Menu", "Ingredients"
        };
        if (string.Equals(plan, "Micro", StringComparison.OrdinalIgnoreCase))
            return micro;

        var small = new HashSet<string>(micro, StringComparer.OrdinalIgnoreCase)
        {
            "Supply chain", "Payroll", "Financial statements", "Dashboard", "Business intelligence"
        };
        if (string.Equals(plan, "Small", StringComparison.OrdinalIgnoreCase))
            return small;

        return new HashSet<string>(small, StringComparer.OrdinalIgnoreCase)
        {
            "Human resource", "Branching"
        };
    }
}