using System.Threading.RateLimiting;

namespace CurrencyConverter.Api.RateLimiting;

public static class RateLimiterExtensions
{
    public static IServiceCollection AddClientRateLimiting(this IServiceCollection services)
    {
        services.AddRateLimiter(o =>
        {
            o.RejectionStatusCode = 429;
            o.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(http =>
            {
                var clientId = http.User?.FindFirst("client_id")?.Value
                    ?? http.Request.Headers["X-Client-Id"].FirstOrDefault()
                    ?? "anonymous";
                return RateLimitPartition.GetTokenBucketLimiter(clientId, _ => new TokenBucketRateLimiterOptions
                {
                    TokenLimit = 100,
                    QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                    QueueLimit = 0,
                    ReplenishmentPeriod = TimeSpan.FromSeconds(1),
                    TokensPerPeriod = 5,
                    AutoReplenishment = true
                });
            });
        });
        return services;
    }
}
