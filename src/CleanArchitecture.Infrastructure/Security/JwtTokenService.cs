using CleanArchitecture.Application.Interfaces;
using CleanArchitecture.Domain.Entities.Auth;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace CleanArchitecture.Infrastructure.Security;
public sealed class JwtTokenService : IJwtTokenService
{
    private readonly IConfiguration _cfg;
    public JwtTokenService(IConfiguration cfg)=>_cfg=cfg;

    public (string accessToken, DateTime expires) CreateAccessToken(User user, IReadOnlyList<string> roles)
    {
        var issuer=_cfg["Jwt:Issuer"]!; 
        var audience=_cfg["Jwt:Audience"]!; 
        var key=_cfg["Jwt:Key"]!; 
        var minutes=int.Parse(_cfg["Jwt:AccessTokenMinutes"]!);
        var claims = new List<Claim>{ new(JwtRegisteredClaimNames.Sub, user.Id.ToString()), new(JwtRegisteredClaimNames.UniqueName, user.Username), new(ClaimTypes.NameIdentifier, user.Id.ToString()) };
        claims.AddRange(roles.Select(r=>new Claim(ClaimTypes.Role,r)));
        var signingKey=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
        var creds=new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);
        var expires=DateTime.UtcNow.AddMinutes(minutes);
        var token=new JwtSecurityToken(issuer,audience,claims,expires:expires,signingCredentials:creds);
        return (new JwtSecurityTokenHandler().WriteToken(token), expires);
    }
    public (string refreshToken, DateTime expires) CreateRefreshToken()
    {
        var bytes=RandomNumberGenerator.GetBytes(64);
        var token=Convert.ToBase64String(bytes);
        return (token, DateTime.UtcNow.AddDays(int.Parse(_cfg["Jwt:RefreshTokenDays"]!)));
    }
}
