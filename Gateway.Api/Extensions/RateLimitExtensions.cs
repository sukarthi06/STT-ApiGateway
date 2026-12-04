using System.Threading.RateLimiting;

namespace Gateway.Api.Extensions;

public static class RateLimitExtensions
{
    // The name a route uses in its "RateLimiterPolicy" setting.
    private const string AudioPolicy = "audio";

    public static IServiceCollection AddGatewayRateLimiting(this IServiceCollection services, IConfiguration configuration)
    {
        var requestsPerMinute = configuration.GetValue<int>("RateLimiting:AudioRequestsPerMinute");
        if (requestsPerMinute <= 0)
            throw new InvalidOperationException("RateLimiting:AudioRequestsPerMinute must be greater than 0.");

        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

            // A separate counter for each caller address.
            options.AddPolicy(AudioPolicy, context => RateLimitPartition.GetFixedWindowLimiter(
                context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = requestsPerMinute,
                    Window = TimeSpan.FromMinutes(1)
                }));
        });

        return services;
    }
}