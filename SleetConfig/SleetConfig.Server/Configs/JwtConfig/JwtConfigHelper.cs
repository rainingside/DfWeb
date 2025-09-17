using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SleetConfig.Server.Configs.JwtConfig;

public class JwtConfigHelper
{
    private readonly JwtOptions _options;

    public JwtConfigHelper(JwtOptions options)
    {
        _options = options;
    }

    public string CreateToken(int userId)
    {
        var claims = new[]
       {
            new Claim(JwtTokenClaimTypes.UserId, userId.ToString())
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.IssuerSigningKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: _options.ValidIssuer,
            audience: _options.ValidAudience,
            claims: claims,
            expires: DateTime.Now.AddMinutes(Convert.ToDouble(_options.Lifetime * 60)),
            signingCredentials: creds
        );
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
