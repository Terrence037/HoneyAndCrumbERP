using System.Security.Claims;
using ERP.infrastructure.data;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace ERP.api.Security;

public interface IJwtTokenService
{
    /// <param name="companyId">0 for a Super Admin, who belongs to no company.</param>
    string CreateToken(ApplicationUser user, int companyId, IEnumerable<string> permissions);
}

public class JwtTokenService : IJwtTokenService
{
    private readonly JwtSettings _settings;

    public JwtTokenService(JwtSettings settings) => _settings = settings;

    public string CreateToken(ApplicationUser user, int companyId, IEnumerable<string> permissions)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Name, user.UserName ?? string.Empty),
            new(ClaimTypes.Role, user.Role),
            new("cid", companyId.ToString())
        };
        claims.AddRange(permissions.Select(p => new Claim("perm", p)));

        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Issuer = _settings.Issuer,
            Audience = _settings.Audience,
            Expires = DateTime.UtcNow.AddHours(_settings.ExpiryHours),
            SigningCredentials = new SigningCredentials(_settings.SigningKey, SecurityAlgorithms.HmacSha256)
        };

        return new JsonWebTokenHandler().CreateToken(descriptor);
    }
}
