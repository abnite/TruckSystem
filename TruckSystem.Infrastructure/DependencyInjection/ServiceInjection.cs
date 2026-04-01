using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TruckSystem.Application.Context;
using TruckSystem.Application.Identity;
using TruckSystem.Application.Interfaces;
using TruckSystem.Application.UnitOfWork;
using TruckSystem.Infrastructure.Helpers;
using TruckSystem.Infrastructure.Persistence;
using TruckSystem.Infrastructure.Persistence.Conbis;
using TruckSystem.Infrastructure.Services.Implementation;
using TruckSystem.Infrastructure.UnitOfWork;

namespace TruckSystem.Infrastructure.DependencyInjection;

public static class ServiceInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // DbContext
        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseSqlServer(
                configuration.GetConnectionString("TruckDefault"),
                sql =>
                {
                    sql.CommandTimeout(180);
                    sql.EnableRetryOnFailure(3);
                });
        });

        services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<ApplicationDbContext>());

        // Conbis (read-only MySQL external database)
        services.AddDbContext<ConbisDbContext>(options =>
        {
            var connStr = configuration.GetConnectionString("ConbisDB")
                ?? throw new InvalidOperationException("ConbisDB connection string is not configured.");
            options.UseMySql(connStr, ServerVersion.AutoDetect(connStr), mysql =>
            {
                mysql.CommandTimeout(60);
            });
        });
        services.AddScoped<IConbisService, ConbisService>();

        // HTTP Context
        services.AddHttpContextAccessor();

        // Current User
        services.AddScoped<ICurrentUserService, CurrentUserService>();

        // Helpers
        services.AddScoped<DateCalculationHelper>();
        services.AddScoped<InterchangeNumberGenerator>();

        // Business Services
        services.AddScoped<ITruckService, TruckService>();
        services.AddScoped<IContainerService, ContainerService>();
        services.AddScoped<IWaitingAreaService, WaitingAreaService>();
        services.AddScoped<IWaiverService, WaiverService>();
        services.AddScoped<IPaymentService, PaymentService>();
        services.AddScoped<IExitTruckService, ExitTruckService>();
        services.AddScoped<IInterchangeService, InterchangeService>();
        services.AddScoped<ITmsService, TmsService>();
        services.AddScoped<IAppointmentService, AppointmentService>();
        services.AddScoped<ISettingsService, SettingsService>();
        services.AddScoped<IReportService, ReportService>();
        services.AddScoped<IDriverService, DriverService>();

        // Access Control Services
        services.AddScoped<IModuleService, ModuleService>();
        services.AddScoped<IComponentService, ComponentService>();
        services.AddScoped<IPermissionService, PermissionService>();
        services.AddScoped<IComponentPermissionService, ComponentPermissionService>();
        services.AddScoped<IModuleComponentService, ModuleComponentService>();
        services.AddScoped<IModuleComponentPermissionService, ModuleComponentPermissionService>();

        // UnitOfWork
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // AutoMapper
        services.AddAutoMapper(typeof(ServiceInjection).Assembly);

        return services;
    }
}
