using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ERP.api.Security;

/// <summary>
/// Whether the API requires a valid login. Always true outside Development;
/// in Development it can be switched off with "Auth:Enforce": false so the offline
/// local API keeps working without the cloud's tokens.
/// </summary>
public class AuthOptions
{
    public bool Enforce { get; init; } = true;
}

/// <summary>
/// Tenant isolation: a signed-in user can only reach routes for their own company.
/// Super Admin may reach any company.
/// </summary>
public class TenantAccessFilter : IAsyncActionFilter
{
    public Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var user = context.HttpContext.User;

        if (user.Identity?.IsAuthenticated == true
            && !user.IsInRole("SuperAdmin")
            && context.RouteData.Values.TryGetValue("companyId", out var raw)
            && int.TryParse(Convert.ToString(raw, CultureInfo.InvariantCulture), out var routeCompanyId))
        {
            var tokenCompanyId = int.TryParse(user.FindFirst("cid")?.Value, out var cid) ? cid : -1;
            if (tokenCompanyId != routeCompanyId)
            {
                context.Result = new ObjectResult(new { message = "You do not have access to this company's data." })
                {
                    StatusCode = StatusCodes.Status403Forbidden
                };
                return Task.CompletedTask;
            }
        }

        return next();
    }
}

/// <summary>
/// Restricts a controller or action to the listed roles, or to users who have been
/// granted the given module permission (Staff &amp; Permissions, for example).
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class RequireAccessAttribute : Attribute, IAuthorizationFilter
{
    /// <summary>Comma-separated role names, e.g. "SuperAdmin,Owner".</summary>
    public string Roles { get; set; } = string.Empty;

    /// <summary>A module permission that also grants access.</summary>
    public string? Permission { get; set; }

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var user = context.HttpContext.User;

        if (user.Identity?.IsAuthenticated != true)
        {
            var enforce = context.HttpContext.RequestServices.GetRequiredService<AuthOptions>().Enforce;
            if (enforce) context.Result = new UnauthorizedResult();
            return;
        }

        var roles = Roles.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var allowed = roles.Any(r => user.IsInRole(r))
                      || (!string.IsNullOrEmpty(Permission) && user.HasClaim("perm", Permission));

        if (!allowed)
        {
            context.Result = new ObjectResult(new { message = "You do not have permission to perform this action." })
            {
                StatusCode = StatusCodes.Status403Forbidden
            };
        }
    }
}
