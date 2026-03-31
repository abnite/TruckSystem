using Serilog;
using TruckSystem.Infrastructure.DependencyInjection;
using TruckSystem.Infrastructure.Services.Implementation;
using TruckSystem.WebApi.Middleware;

var builder = WebApplication.CreateBuilder(args);

// ── Serilog ──────────────────────────────────────────────────────────────────
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("logs/trucksystem-.txt", rollingInterval: RollingInterval.Day, retainedFileCountLimit: 14)
    .CreateLogger();

builder.Host.UseSerilog();

// ── Services ─────────────────────────────────────────────────────────────────
builder.Services.AddControllers();

// Infrastructure (DbContext, services, AutoMapper, UnitOfWork)
builder.Services.AddInfrastructure(builder.Configuration);

// CentralLogin JWT authentication + policy-based authorisation
builder.Services.AddCentralLoginAuth(builder.Configuration);

// CORS
builder.Services.AddCorsPolicy(builder.Configuration);

// Swagger with JWT bearer support
builder.Services.AddSwaggerWithJwt();

// Database seeder
builder.Services.AddScoped<DatabaseSeeder>();

var app = builder.Build();

// ── Seed database ─────────────────────────────────────────────────────────────
if (app.Environment.IsDevelopment() || args.Contains("--seed"))
{
    using var scope = app.Services.CreateScope();
    var seeder = scope.ServiceProvider.GetRequiredService<DatabaseSeeder>();
    await seeder.SeedAsync();
}

// ── Middleware pipeline ───────────────────────────────────────────────────────
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "TruckSystem API v1");
        c.RoutePrefix = string.Empty;  // Swagger at root /
    });
}

app.UseHttpsRedirection();
app.UseCors(TruckSystem.Infrastructure.DependencyInjection.CorsInjection.PolicyName);
app.UseSerilogRequestLogging();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

try
{
    Log.Information("Starting TruckSystem API");
    await app.RunAsync();
}
catch (Exception ex)
{
    Log.Fatal(ex, "TruckSystem API terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
