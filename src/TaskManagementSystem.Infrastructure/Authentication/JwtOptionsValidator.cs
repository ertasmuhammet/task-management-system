using Microsoft.Extensions.Options;

namespace TaskManagementSystem.Infrastructure.Authentication;

public class JwtOptionsValidator : IValidateOptions<JwtOptions>
{
    public ValidateOptionsResult Validate(
        string? name,
        JwtOptions options)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(options.SecretKey))
        {
            errors.Add("JWT SecretKey boş olamaz.");
        }
        else if (options.SecretKey.Length < 32)
        {
            errors.Add("JWT SecretKey en az 32 karakter olmalıdır.");
        }

        if (string.IsNullOrWhiteSpace(options.Issuer))
        {
            errors.Add("JWT Issuer boş olamaz.");
        }

        if (string.IsNullOrWhiteSpace(options.Audience))
        {
            errors.Add("JWT Audience boş olamaz.");
        }

        if (options.AccessTokenExpirationMinutes <= 0)
        {
            errors.Add(
                "JWT access token geçerlilik süresi 0'dan büyük olmalıdır.");
        }

        if (options.RefreshTokenExpirationDays <= 0)
        {
            errors.Add(
                "JWT refresh token geçerlilik süresi 0'dan büyük olmalıdır.");
        }

        if (errors.Count > 0)
        {
            return ValidateOptionsResult.Fail(errors);
        }

        return ValidateOptionsResult.Success;
    }
}