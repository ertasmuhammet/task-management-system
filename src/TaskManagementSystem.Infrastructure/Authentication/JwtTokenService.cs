using TaskManagementSystem.Application.Abstractions.Authentication;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using TaskManagementSystem.Application.Abstractions.Security;
using TaskManagementSystem.Application.Abstractions.Security.Models;

namespace TaskManagementSystem.Infrastructure.Authentication;

public class JwtTokenService : IJwtTokenService
{
    private readonly JwtOptions _jwtOptions;

    public JwtTokenService(IOptions<JwtOptions> jwtOptions)
    {
        _jwtOptions = jwtOptions.Value;
    }
    public AccessTokenResult GenerateAccessToken(AccessTokenRequest request)
    {
        var claims = new List<Claim>
        {
            new(
                AppClaimTypes.UserId,
                request.UserId.ToString()),

            new(
                AppClaimTypes.Email,
                request.Email),

            new(
                AppClaimTypes.Role,
                request.Role),

            new(
                JwtRegisteredClaimNames.Jti,
                Guid.NewGuid().ToString())
        };

        var securityKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_jwtOptions.SecretKey));

        var signingCredentials = new SigningCredentials(
            securityKey,
            SecurityAlgorithms.HmacSha256);

        var expiresAtUtc = DateTime.UtcNow.AddMinutes(
            _jwtOptions.AccessTokenExpirationMinutes);

        var jwtToken = new JwtSecurityToken(
            issuer: _jwtOptions.Issuer,
            audience: _jwtOptions.Audience,
            claims: claims,
            expires: expiresAtUtc,
            signingCredentials: signingCredentials);

        var tokenHandler = new JwtSecurityTokenHandler();
        var token = tokenHandler.WriteToken(jwtToken);

        return new AccessTokenResult(
            token,
            expiresAtUtc);
    }
}