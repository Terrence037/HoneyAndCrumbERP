using ERP.api.Dtos;
using ERP.api.Security;
using ERP.domain.entities;
using ERP.infrastructure.data;
using Microsoft.AspNetCore.Authorization;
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
    private readonly IConfiguration _configuration;
    private readonly IJwtTokenService _jwt;

    public AuthController(
        MasterErpDbContext masterDb,
        UserManager<ApplicationUser> userManager,
        IConfiguration configuration,
        IJwtTokenService jwt)
    {
        _masterDb = masterDb;
        _userManager = userManager;
        _configuration = configuration;
        _jwt = jwt;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] ErpLoginRequest req)
    {
        var username = req.Username.Trim();
        var pinnedCode = _configuration["PinnedTenant:CompanyCode"];
        var requestedCode = string.IsNullOrWhiteSpace(req.CompanyCode) ? pinnedCode : req.CompanyCode.Trim();

        ApplicationUser? user = null;
        Company? company = null;

        if (!string.IsNullOrWhiteSpace(requestedCode) &&
            !requestedCode.Equals("ADMIN", StringComparison.OrdinalIgnoreCase))
        {
            company = await _masterDb.Companies.AsNoTracking()
                .FirstOrDefaultAsync(c => c.CompanyCode == requestedCode && c.IsActive);

            if (company is not null)
            {
                user = await _masterDb.Users.FirstOrDefaultAsync(u =>
                    u.CompanyId == company.CompanyId &&
                    u.UserName == username &&
                    u.IsActive);
            }
        }

        // Allow SuperAdmin login with just username + password too
        if (user is null)
        {
            user = await _masterDb.Users.FirstOrDefaultAsync(u =>
                u.UserName == username &&
                u.Role == "SuperAdmin" &&
                u.IsActive);
            if (user is not null) company = null;
        }

        if (user is null || !await _userManager.CheckPasswordAsync(user, req.Password))
            return Unauthorized();

        var permissions = await _masterDb.UserPermissions
            .AsNoTracking()
            .Where(p => p.UserId == user.Id)
            .Select(p => p.ModuleName)
            .ToArrayAsync();

        var addOnModules = company is null
            ? Array.Empty<string>()
            : await _masterDb.CompanyAddOns
                .AsNoTracking()
                .Where(a => a.CompanyId == company.CompanyId)
                .Select(a => a.ModuleName)
                .ToArrayAsync();

        return Ok(new
        {
            token = _jwt.CreateToken(user, company?.CompanyId ?? 0, permissions),
            userId = user.Id,
            companyId = company?.CompanyId ?? 0,
            companyCode = company?.CompanyCode ?? "ADMIN",
            companyName = company?.CompanyName ?? "Honey & Crumb Platform",
            username = user.UserName,
            fullName = user.FullName,
            role = user.Role,
            branchId = user.BranchId,
            branchName = string.IsNullOrWhiteSpace(user.BranchName) ? "(Main)" : user.BranchName,
            subscriptionPlan = company?.SubscriptionPlan ?? "Medium",
            permissions,
            addOnModules
        });
    }

    [HttpPost("verify-override")]
    public async Task<IActionResult> VerifyOverride([FromBody] VerifyOverrideRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.AccessCode))
            return Unauthorized(new { message = "Access code is required." });

        // A signed-in user may only verify codes for their own company.
        if (User.Identity?.IsAuthenticated == true
            && !User.IsInRole("SuperAdmin")
            && User.FindFirst("cid")?.Value != req.CompanyId.ToString())
            return StatusCode(StatusCodes.Status403Forbidden, new { message = "Access denied." });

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

        return Unauthorized(new { message = "Invalid Manager or Owner access code." });
    }
}
