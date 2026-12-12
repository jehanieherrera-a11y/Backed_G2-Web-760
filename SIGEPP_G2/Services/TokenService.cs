using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using SIGEPP_G2.Extensions;
using SIGEPP_G2.Models;
using SIGEPP_G2.Settings;

namespace SIGEPP_G2.Services;

public class TokenService(IOptions<JwtSettings> options) : ITokenService
{
    public (string Token, DateTime ExpiresAt) CreateToken(AppUser user)
    {
        var jwt = options.Value;
        var now = DateTime.UtcNow;
        var expires = now.AddMinutes(jwt.ExpirationMinutes);

        var claims = new Dictionary<string, object>
        {
            [AppClaims.UserId] = user.Id,
            [AppClaims.Email] = user.Email,
            [AppClaims.Role] = user.Role,
            ["jti"] = Guid.NewGuid().ToString()
        };
        
        if (!string.IsNullOrWhiteSpace(user.CompanyId))
            claims[AppClaims.CompanyId] = user.CompanyId;

        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = jwt.Issuer,
            Audience = jwt.Audience,
            IssuedAt = now,
            NotBefore = now,
            Expires = expires,
            Claims = claims,
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SecretKey)),
                SecurityAlgorithms.HmacSha256)
        };
        
        var token = new JsonWebTokenHandler().CreateToken(descriptor);
        return (token, expires);
    }
}