using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using TruckSystem.Data;
using TruckSystem.Models;

namespace TruckSystem.Services
{
    public class AssignmentExpiryService : BackgroundService
    {
        private readonly ILogger<AssignmentExpiryService> _logger;
        private readonly IServiceProvider _services;

        public AssignmentExpiryService(IServiceProvider services,
            ILogger<AssignmentExpiryService> logger)
        {
            _services = services;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Assignment Expiry Service running.");

            while (!stoppingToken.IsCancellationRequested)
            {
                using (var scope = _services.CreateScope())
                {
                    var dbContext = scope.ServiceProvider
                        .GetRequiredService<TruckDbContext>();

                    var expiredAssignments = await dbContext.TmsTruckDailyAssignments
                        .Where(a => a.Status == AssignmentStatus.Active &&
                                    a.ExpiryDate < DateTime.Now)
                        .ToListAsync();

                    if (expiredAssignments.Any())
                    {
                        foreach (var assignment in expiredAssignments)
                        {
                            assignment.Status = AssignmentStatus.Expired;
                            _logger.LogInformation($"Expired assignment for truck {assignment.TmsTruckRegisterId}");
                        }

                        await dbContext.SaveChangesAsync();
                    }
                }

                // Check every 5 minutes
                await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
            }
        }
    }
}