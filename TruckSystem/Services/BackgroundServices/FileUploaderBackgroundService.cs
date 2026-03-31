using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace TruckSystem.Services.BackgroundServices
{
    public class FileUploaderBackgroundService:BackgroundService
    {
        private readonly ILogger<FileUploaderBackgroundService> _logger;
       // private readonly NetworkFileProcessor _fileProcessor;
        private readonly IServiceProvider _serviceProvider;

        public FileUploaderBackgroundService(ILogger<FileUploaderBackgroundService> logger, IServiceProvider serviceProvider)
        {
            _logger = logger;
         //   _fileProcessor = fileProcessor;
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var fileProcessor = scope.ServiceProvider.GetRequiredService<NetworkFileProcessor>();
                        await fileProcessor.ProcessFilesAsync(stoppingToken);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in processing service loop.");
                }

                await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken); // Wait 5 minutes before reprocessing
            }
        }
    }
}