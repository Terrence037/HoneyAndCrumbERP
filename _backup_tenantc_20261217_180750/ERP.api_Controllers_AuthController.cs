using ERP.api.Dtos;
using ERP.domain.entities;
using ERP.infrastructure.data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ERP.api.Controllers;

[ApiController]
[Route("auth")]
public class AuthController : ControllerBase
{
    private readonly MasterErpDbContext _masterDb;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IWebHostEnvironment _env;

    public AuthController(
        MasterErpDbContext masterDb,
        UserManager<ApplicationUser> userManager,
        IWebHostEnvironment env)
    {
        _masterDb = masterDb;
        _userManager = userManager;
        _env = env;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] ErpLoginRequest req)
    {
        ApplicationUser? user;
        Company? company = null;

        if (string.IsNullOrWhiteSpace(req.CompanyCode) ||
            req.CompanyCode.Trim().Equals("ADMIN", StringComparison.OrdinalIgnoreCase))
        {
            user = await _masterDb.Users.FirstOrDefaultAsync(u =>
                u.UserName == req.Username.Trim() &&
                u.Role == "SuperAdmin" &&
                u.IsActive);
        }
        else
        {
            var code = req.CompanyCode.Trim();
            company = await _masterDb.Companies.AsNoTracking()
                .FirstOrDefaultAsync(c => c.CompanyCode == code && c.IsActive);

            if (company is null)
                return Unauthorized();

            user = await _masterDb.Users.FirstOrDefaultAsync(u =>
                u.CompanyId == company.CompanyId &&
                u.UserName == req.Username.Trim() &&
                u.IsActive);
        }

        if (user is null || !await _userManager.CheckPasswordAsync(user, req.Password))
            return Unauthorized();

        var permissions = await _masterDb.UserPermissions
            .AsNoTracking()
            .Where(p => p.UserId == user.Id)
            .Select(p => p.ModuleName)
            .ToArrayAsync();

        return Ok(new
        {
            companyId = company?.CompanyId ?? 0,
            companyCode = company?.CompanyCode ?? "ADMIN",
            companyName = company?.CompanyName ?? "Honey & Crumb Platform",
            username = user.UserName,
            fullName = user.FullName,
            role = user.Role,
            subscriptionPlan = company?.SubscriptionPlan ?? "Medium",
            permissions
        });
    }

    [HttpPost("seed-dev")]
    public async Task<IActionResult> SeedDev()
    {
        if (!_env.IsDevelopment())
            return NotFound();

        var compA = await _masterDb.Companies.FirstOrDefaultAsync(c => c.CompanyCode == "COMP-A");
        if (compA is null)
        {
            compA = new Company
            {
                CompanyCode = "COMP-A",
                CompanyName = "Honey & Crumb Tenant A",
                SubscriptionPlan = "Medium",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };
            _masterDb.Companies.Add(compA);
            await _masterDb.SaveChangesAsync();

            _masterDb.CompanyDatabases.Add(new CompanyDatabase
            {
                CompanyId = compA.CompanyId,
                ServerName = "(localdb)\\mssqllocaldb",
                DatabaseName = "HoneyCrumbTenantA",
                CredentialKey = "TenantA",
                IsActive = true
            });
            await _masterDb.SaveChangesAsync();
        }

        var compB = await _masterDb.Companies.FirstOrDefaultAsync(c => c.CompanyCode == "COMP-B");
        if (compB is null)
        {
            compB = new Company
            {
                CompanyCode = "COMP-B",
                CompanyName = "Honey & Crumb Tenant B",
                SubscriptionPlan = "Micro",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };
            _masterDb.Companies.Add(compB);
            await _masterDb.SaveChangesAsync();

            _masterDb.CompanyDatabases.Add(new CompanyDatabase
            {
                CompanyId = compB.CompanyId,
                ServerName = "(localdb)\\mssqllocaldb",
                DatabaseName = "HoneyCrumbTenantB",
                CredentialKey = "TenantB",
                IsActive = true
            });
            await _masterDb.SaveChangesAsync();
        }

        async Task EnsureUser(string username, string password, int? companyId, string fullName, string role, string[] perms)
        {
            var existing = await _userManager.FindByNameAsync(username);
            if (existing is null)
            {
                existing = new ApplicationUser
                {
                    UserName = username,
                    CompanyId = companyId,
                    FullName = fullName,
                    Role = role,
                    IsActive = true
                };
                await _userManager.CreateAsync(existing, password);
            }

            if (perms.Length > 0 && !await _masterDb.UserPermissions.AnyAsync(p => p.UserId == existing.Id))
            {
                foreach (var m in perms)
                {
                    _masterDb.UserPermissions.Add(new UserPermission { UserId = existing.Id, ModuleName = m });
                }
                await _masterDb.SaveChangesAsync();
            }
        }



        await EnsureUser("superadmin", "Admin123!", null, "Developer Super Admin", "SuperAdmin", Array.Empty<string>());
        await EnsureUser("owner1", "Owner123!", compA.CompanyId, "Tenant A Owner", "Owner", Array.Empty<string>());
        await EnsureUser("manager1", "Manager123!", compA.CompanyId, "Tenant A Manager", "Manager",
            new[] { "Dashboard", "Menu", "Customers", "Ingredients", "Supply chain", "Operational reports" });
        await EnsureUser("staff1", "Staff123!", compA.CompanyId, "Tenant A Staff", "Staff",
            new[] { "Dashboard", "Sales", "Record payment", "Track order status" });

        return Ok(new { message = "Local companies and dev users seeded." });
    }

    [HttpPost("bootstrap")]
    public async Task<IActionResult> BootstrapCloud()
    {
        if (await _masterDb.Users.AnyAsync())
            return Conflict(new { message = "Already initialized." });

        var compA = await _masterDb.Companies.FirstOrDefaultAsync(c => c.CompanyCode == "COMP-A");
        if (compA is null)
        {
            compA = new Company
            {
                CompanyCode = "COMP-A",
                CompanyName = "Honey & Crumb Tenant A",
                SubscriptionPlan = "Micro",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };
            _masterDb.Companies.Add(compA);
            await _masterDb.SaveChangesAsync();

            _masterDb.CompanyDatabases.Add(new CompanyDatabase
            {
                CompanyId = compA.CompanyId,
                ServerName = "db80677.public.databaseasp.net,1433",
                DatabaseName = "db80677",
                CredentialKey = "TenantA",
                IsActive = true
            });
            await _masterDb.SaveChangesAsync();
        }

        var compB = await _masterDb.Companies.FirstOrDefaultAsync(c => c.CompanyCode == "COMP-B");
        if (compB is null)
        {
            compB = new Company
            {
                CompanyCode = "COMP-B",
                CompanyName = "Honey & Crumb Tenant B",
                SubscriptionPlan = "Micro",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };
            _masterDb.Companies.Add(compB);
            await _masterDb.SaveChangesAsync();

            _masterDb.CompanyDatabases.Add(new CompanyDatabase
            {
                CompanyId = compB.CompanyId,
                ServerName = "db80678.public.databaseasp.net,1433",
                DatabaseName = "db80678",
                CredentialKey = "TenantB",
                IsActive = true
            });
            await _masterDb.SaveChangesAsync();
        }

        async Task EnsureUser(string username, string password, int? companyId, string fullName, string role, string[] perms)
        {
            var u = await _userManager.FindByNameAsync(username);
            if (u is null)
            {
                u = new ApplicationUser
                {
                    UserName = username,
                    CompanyId = companyId,
                    FullName = fullName,
                    Role = role,
                    IsActive = true
                };
                await _userManager.CreateAsync(u, password);
            }

            if (perms.Length > 0 && !await _masterDb.UserPermissions.AnyAsync(p => p.UserId == u.Id))
            {
                foreach (var m in perms)
                    _masterDb.UserPermissions.Add(new UserPermission { UserId = u.Id, ModuleName = m });
                await _masterDb.SaveChangesAsync();
            }
        }

        await EnsureUser("superadmin", "Admin123!", null, "Developer Super Admin", "SuperAdmin", Array.Empty<string>());
        await EnsureUser("owner1", "Owner123!", compA.CompanyId, "Tenant A Owner", "Owner", Array.Empty<string>());
        await EnsureUser("manager1", "Manager123!", compA.CompanyId, "Tenant A Manager", "Manager",
            new[] { "Dashboard", "Menu", "Customers", "Ingredients", "Supply chain", "Operational reports" });
        await EnsureUser("staff1", "Staff123!", compA.CompanyId, "Tenant A Staff", "Staff",
            new[] { "Dashboard", "Sales", "Record payment", "Track order status" });

        return Ok(new { message = "Cloud Master bootstrapped successfully." });
    }
    [HttpPost("verify-override")]
    public async Task<IActionResult> VerifyOverride([FromBody] VerifyOverrideRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.AccessCode))
            return Unauthorized(new { message = "Access code is required." });

        var code = req.AccessCode.Trim();
        var approvers = await _masterDb.Users
            .Where(u => u.CompanyId == req.CompanyId && u.IsActive && (u.Role == "Owner" || u.Role == "Manager"))
            .ToListAsync();

        foreach (var approver in approvers)
        {
            if (!string.IsNullOrWhiteSpace(approver.OverridePin) &&
                string.Equals(approver.OverridePin, code, StringComparison.Ordinal))
            {
                return Ok(new { authorizedBy = approver.FullName, role = approver.Role });
            }

            if (await _userManager.CheckPasswordAsync(approver, code))
            {
                return Ok(new { authorizedBy = approver.FullName, role = approver.Role });
            }
        }

        return Unauthorized(new { message = "Invalid Manager or Admin access code." });
    }
}