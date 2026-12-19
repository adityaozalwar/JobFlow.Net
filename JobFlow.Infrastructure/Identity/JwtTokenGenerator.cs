using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using JobFlow.Application.DTOs;
using JobFlow.Application.Interfaces.IService;
using JobFlow.Application.Models;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace JobFlow.Infrastructure.Identity;

public class JwtTokenGenerator(IOptions<JwtSettings> options) : IJwtTokenGenerator
{
    private readonly JwtSettings _settings = options.Value;

    public JwtTokenResult GenerateToken(AuthUser user)
    {
        var claims = new List<Claim>
        {
            new("sub", user.Id),
            new("email", user.Email),
            new("name", user.Email),
            new("jti", Guid.NewGuid().ToString())
        };
        claims.AddRange(user.Roles.Select(r => new Claim("role", r)));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.SecretKey));
        var expires = DateTime.UtcNow.AddMinutes(_settings.AccessTokenMinutes);

        var token = new JwtSecurityToken(
            issuer: _settings.Issuer,
            audience: _settings.Audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: expires,
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

        return new JwtTokenResult(new JwtSecurityTokenHandler().WriteToken(token), expires);
    }
}