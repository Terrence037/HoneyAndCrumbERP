using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace ERP.api.Security;

/// <summary>Settings for the JSON Web Tokens issued at login.</summary>
public class JwtSettings
{
    public string Key { get; init; } = string.Empty;
    public string Issuer { get; init; } = "HoneyAndCrumb.ERP";
    public string Audience { get; init; } = "HoneyAndCrumb.Client";
    public int ExpiryHours { get; init; } = 12;

    public SymmetricSecurityKey SigningKey => new(Encoding.UTF8.GetBytes(Key));

    public static JwtSettings FromConfiguration(IConfiguration configuration)
    {
        var key = configuration["Jwt:Key"];
        if (string.IsNullOrWhiteSpace(key) || key.Length < 32)
        {
            throw new InvalidOperationException(
                "Jwt:Key is missing or too short. Set 'Jwt:Key' (or the environment variable 'Jwt__Key') " +
                "to a random secret of at least 32 characters. Never commit the real key.");
        }

        return new JwtSettings
        {
            Key = key,
            Issuer = configuration["Jwt:Issuer"] ?? "HoneyAndCrumb.ERP",
            Audience = configuration["Jwt:Audience"] ?? "HoneyAndCrumb.Client",
            ExpiryHours = int.TryParse(configuration["Jwt:ExpiryHours"], out var h) && h > 0 ? h : 12
        };
    }

    public TokenValidationParameters CreateValidationParameters() => new()
    {
        ValidateIssuer = true,
        ValidIssuer = Issuer,
        ValidateAudience = true,
        ValidAudience = Audience,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = SigningKey,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.FromMinutes(2),
        RoleClaimType = System.Security.Claims.ClaimTypes.Role,
        NameClaimType = System.Security.Claims.ClaimTypes.Name
    };
}
