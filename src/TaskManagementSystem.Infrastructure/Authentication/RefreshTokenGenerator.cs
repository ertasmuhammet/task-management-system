using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using TaskManagementSystem.Application.Abstractions.Security;
using TaskManagementSystem.Application.Abstractions.Security.Models;

namespace TaskManagementSystem.Infrastructure.Authentication;

public class RefreshTokenGenerator : IRefreshTokenGenerator
{
    private const int TokenSizeInBytes = 64;
    private readonly JwtOptions _jwtOptions;

    public RefreshTokenGenerator(IOptions<JwtOptions> jwtOptions)
    {
        _jwtOptions = jwtOptions.Value;
    }

    public RefreshTokenResult Generate()
    {
        byte[] randomBytes =
            RandomNumberGenerator.GetBytes(TokenSizeInBytes);

        string token = Base64UrlEncoder.Encode(randomBytes);

        DateTime expiresAtUtc = DateTime.UtcNow.AddDays(
            _jwtOptions.RefreshTokenExpirationDays);

        return new RefreshTokenResult(
            token,
            expiresAtUtc);
    }

    public string Hash(string token)
    {
        byte[] hashBytes = SHA256.HashData(Encoding.UTF8.GetBytes(token));

        return Convert.ToHexString(hashBytes).ToLowerInvariant();
    }
}