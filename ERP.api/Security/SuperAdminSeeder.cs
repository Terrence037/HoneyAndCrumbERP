using ERP.infrastructure.data;
using Microsoft.AspNetCore.Identity;

namespace ERP.api.Security;

/// <summary>
/// Creates (or resets the password of) the platform Super Admin from configuration.
/// It does nothing unless Seed:SuperAdmin:UserName and Seed:SuperAdmin:Password are set, and the
/// password is never logged. Keep the values in user-secrets or environment variables, not in git.
/// </summary>
public static class SuperAdminSeeder
{
    public static async Task EnsureAsync(IServiceProvider services, IConfiguration config, ILogger logger)
    {
        var username = config["Seed:SuperAdmin:UserName"]?.Trim();
        var password = config["Seed:SuperAdmin:Password"];
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            return;   // nothing configured

        try
        {
            var users = services.GetRequiredService<UserManager<ApplicationUser>>();
            var existing = await users.FindByNameAsync(username);

            if (existing is null)
            {
                var admin = new ApplicationUser
                {
                    UserName = username,
                    FullName = config["Seed:SuperAdmin:FullName"] ?? "Platform Super Admin",
                    Role = "SuperAdmin",
                    IsActive = true
                };

                var created = await users.CreateAsync(admin, password);
                if (created.Succeeded)
                    logger.LogInformation("Super Admin '{User}' was created.", username);
                else
                    logger.LogError("Super Admin '{User}' could not be created: {Errors}",
                        username, string.Join("; ", created.Errors.Select(e => e.Description)));
                return;
            }

            if (!string.Equals(existing.Role, "SuperAdmin", StringComparison.Ordinal))
            {
                logger.LogWarning("User '{User}' already exists and is not a Super Admin, so it was left unchanged.", username);
                return;
            }

            if (!config.GetValue<bool>("Seed:SuperAdmin:ResetPassword"))
            {
                logger.LogInformation("Super Admin '{User}' already exists. Set Seed:SuperAdmin:ResetPassword=true to reset its password.", username);
                return;
            }

            foreach (var validator in users.PasswordValidators)
            {
                var check = await validator.ValidateAsync(users, existing, password);
                if (!check.Succeeded)
                {
                    logger.LogError("The new Super Admin password was rejected: {Errors}",
                        string.Join("; ", check.Errors.Select(e => e.Description)));
                    return;
                }
            }

            existing.PasswordHash = users.PasswordHasher.HashPassword(existing, password);
            existing.IsActive = true;
            var updated = await users.UpdateAsync(existing);
            if (updated.Succeeded)
                logger.LogInformation("Super Admin '{User}' password was reset.", username);
            else
                logger.LogError("Super Admin password reset failed: {Errors}",
                    string.Join("; ", updated.Errors.Select(e => e.Description)));
        }
        catch (Exception ex)
        {
            // A missing or unreachable Master database must not stop the API from starting.
            logger.LogError(ex, "Super Admin setup was skipped because of an error.");
        }
    }
}
