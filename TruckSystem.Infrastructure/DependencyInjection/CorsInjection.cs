using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TruckSystem.Application.Options;

namespace TruckSystem.Infrastructure.DependencyInjection;

public static class CorsInjection
{
    public const string PolicyName = "TruckSystemCorsPolicy";

    public static IServiceCollection AddCorsPolicy(this IServiceCollection services, IConfiguration configuration)
    {
        var corsOptions = new CorsOptions();
        configuration.GetSection(CorsOptions.SectionName).Bind(corsOptions);

        services.AddCors(options =>
        {
            options.AddPolicy(PolicyName, policy =>
            {
                if (corsOptions.AllowedOrigins.Length > 0)
                {
                    policy.WithOrigins(corsOptions.AllowedOrigins)
                          .AllowAnyHeader()
                          .AllowAnyMethod()
                          .AllowCredentials();
                }
                else
                {
                    // Development fallback - allow any origin without credentials
                    policy.AllowAnyOrigin()
                          .AllowAnyHeader()
                          .AllowAnyMethod();
                }
            });
        });

        return services;
    }
}
