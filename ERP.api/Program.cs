using ERP.api.Security;
using ERP.infrastructure.data;
using ERP.infrastructure.services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<MasterErpDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("MasterErp"),
        sql => sql.EnableRetryOnFailure()));

builder.Services.AddIdentityCore<ApplicationUser>(options =>
{
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequiredLength = 6;
})
.AddEntityFrameworkStores<MasterErpDbContext>();

builder.Services.AddDbContext<TenantErpDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("TenantErp")));

// ---- Authentication & authorization (JWT) ----
var jwtSettings = JwtSettings.FromConfiguration(builder.Configuration);
builder.Services.AddSingleton(jwtSettings);
builder.Services.AddSingleton<IJwtTokenService, JwtTokenService>();

// Authentication is always enforced outside Development. In Development it can be
// switched off ("Auth:Enforce": false) so the offline local API works without cloud tokens.
var authOptions = new AuthOptions
{
    Enforce = !builder.Environment.IsDevelopment()
              || builder.Configuration.GetValue<bool>("Auth:Enforce", true)
};
builder.Services.AddSingleton(authOptions);

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => options.TokenValidationParameters = jwtSettings.CreateValidationParameters());

if (authOptions.Enforce)
{
    // Every endpoint needs a valid login unless it is marked [AllowAnonymous].
    builder.Services.AddAuthorizationBuilder()
        .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());
}
else
{
    builder.Services.AddAuthorization();
}

builder.Services.AddControllers(options => options.Filters.Add<TenantAccessFilter>());
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();

builder.Services.AddScoped<ITenantDatabaseResolver, TenantDatabaseResolver>();
builder.Services.AddScoped<ITenantDbContextFactory, TenantDbContextFactory>();

var app = builder.Build();

// Optional one-time Super Admin setup (only runs when Seed:SuperAdmin:* is configured).
using (var seedScope = app.Services.CreateScope())
{
    await SuperAdminSeeder.EnsureAsync(seedScope.ServiceProvider, app.Configuration, app.Logger);
}

if (!authOptions.Enforce)
    app.Logger.LogWarning("Authentication is NOT enforced (Development, Auth:Enforce=false). Never use this in production.");

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().AllowAnonymous();
}

// Return a consistent JSON error body instead of a stack trace or HTML page.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler();
    app.UseStatusCodePages();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();