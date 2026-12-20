using ERP.api.Security;
using ERP.api.Seeding;
using ERP.infrastructure.data;
using ERP.infrastructure.services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Optional per-copy overrides (database names, port...). Git-ignored, so each copy of the project
// on a machine can have its own settings without affecting the others.
builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);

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

// One-off command: rebuild the three demo client databases, then exit (no web server is started).
//   dotnet run --launch-profile https -- --seed-demo          (drop and rebuild)
//   dotnet run --launch-profile https -- --seed-demo --no-reset  (only fill databases that are empty)
//   add --yes to skip the confirmation question
if (args.Contains("--seed-demo"))
{
    var seeded = await DemoDataSeeder.RunAsync(
        app.Services, app.Configuration, app.Environment, app.Logger, reset: !args.Contains("--no-reset"), assumeYes: args.Contains("--yes"));
    Environment.ExitCode = seeded ? 0 : 1;
    return;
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