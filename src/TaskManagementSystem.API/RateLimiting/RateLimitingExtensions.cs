using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Mvc;

namespace TaskManagementSystem.API.RateLimiting;

public static class RateLimitPolicies
{
    // Giriş ve token yenileme uç noktaları için kullanılır.
    public const string Authentication = "authentication";
}

public static class RateLimitingExtensions
{
    private const int AuthenticationPermitLimit = 5;
    private static readonly TimeSpan AuthenticationWindow = TimeSpan.FromMinutes(1);

    public static IServiceCollection AddApiRateLimiting(this IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

            // Her IP adresi, dakikada en fazla 5 giriş / yenileme isteği yapabilir.
            // Not: Uygulama bir reverse proxy (Nginx vb.) arkasında çalışıyorsa
            // gerçek istemci IP'si için ForwardedHeaders middleware'i de gerekir.
            options.AddPolicy(RateLimitPolicies.Authentication, httpContext =>
                RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = AuthenticationPermitLimit,
                        Window = AuthenticationWindow,
                        QueueLimit = 0
                    }));

            options.OnRejected = async (context, cancellationToken) =>
            {
                if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
                {
                    context.HttpContext.Response.Headers.RetryAfter =
                        ((int)retryAfter.TotalSeconds).ToString();
                }

                var problemDetails = new ProblemDetails
                {
                    Status = StatusCodes.Status429TooManyRequests,
                    Title = "Çok fazla istek",
                    Detail = "Kısa sürede çok fazla deneme yapıldı. Lütfen biraz sonra tekrar deneyin.",
                    Instance = context.HttpContext.Request.Path
                };

                await context.HttpContext.Response.WriteAsJsonAsync(
                    problemDetails,
                    cancellationToken);
            };
        });

        return services;
    }
}
