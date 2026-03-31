using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using TruckSystem.Application.Options;

namespace TruckSystem.Infrastructure.DependencyInjection;

public static class AuthInjection
{
    public static IServiceCollection AddCentralLoginAuth(this IServiceCollection services, IConfiguration configuration)
    {
        var jwtOptions = new JwtOptions();
        configuration.GetSection(JwtOptions.SectionName).Bind(jwtOptions);

        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = jwtOptions.ValidateIssuer,
                ValidateAudience = jwtOptions.ValidateAudience,
                ValidateLifetime = jwtOptions.ValidateLifetime,
                ValidateIssuerSigningKey = true,
                ValidIssuer = jwtOptions.Issuer,
                ValidAudience = jwtOptions.Audience,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SecretKey)),
                ClockSkew = TimeSpan.Zero
            };

            options.Events = new JwtBearerEvents
            {
                OnAuthenticationFailed = context =>
                {
                    if (context.Exception is SecurityTokenExpiredException)
                        context.Response.Headers.Append("Token-Expired", "true");
                    return Task.CompletedTask;
                }
            };
        });

        services.AddAuthorization(options =>
        {
            // Truck System policies
            options.AddPolicy("CanViewTrucks", p => p.RequireAuthenticatedUser());
            options.AddPolicy("CanManageTrucks", p => p.RequireRole("Admin", "Operation"));
            options.AddPolicy("CanDeleteTrucks", p => p.RequireRole("Admin"));
            options.AddPolicy("CanManageWaivers", p => p.RequireRole("Admin", "Operation", "Audit"));
            options.AddPolicy("CanManageContainers", p => p.RequireRole("Admin", "Operation"));
            options.AddPolicy("CanExitTruck", p => p.RequireRole("Admin", "Operation", "Security"));
            options.AddPolicy("CanManageInterchanges", p => p.RequireRole("Admin", "Operation"));
            options.AddPolicy("CanManageSettings", p => p.RequireRole("Admin"));
            options.AddPolicy("CanViewReports", p => p.RequireRole("Admin", "Operation", "Audit"));
            options.AddPolicy("CanManageAccessControl", p => p.RequireRole("Admin"));
            options.AddPolicy("CanManageTms", p => p.RequireRole("Admin", "Operation", "OperationT1", "OperationT2"));
            options.AddPolicy("CanManageAppointments", p => p.RequireRole("Admin", "Operation", "Logistics"));
        });

        return services;
    }
}
