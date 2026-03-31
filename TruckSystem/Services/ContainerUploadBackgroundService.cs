using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace TruckSystem.Services
{
    public class ContainerUploadBackgroundService : BackgroundService
    {
        private readonly ILogger<ContainerUploadBackgroundService> _logger;
        private readonly IServiceProvider _serviceProvider;
        private readonly IConfiguration _configuration;
        private readonly TimeSpan _interval = TimeSpan.FromMinutes(10); // Change interval as needed

        public ContainerUploadBackgroundService(
            ILogger<ContainerUploadBackgroundService> logger,
            IServiceProvider serviceProvider,
            IConfiguration configuration)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
            _configuration = configuration;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("ContainerUploadBackgroundService is starting.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var uploadService =
                            scope.ServiceProvider.GetRequiredService<INetworkFolderContainerUploadService>();

                        string folderPath = _configuration["ContainerUploadSettings:NetworkFolderPath"];
                        if (!string.IsNullOrWhiteSpace(folderPath))
                        {
                            var (total, success, error, errors) =
                                await uploadService.ProcessFilesFromNetworkFolderAsync(folderPath);
                            _logger.LogInformation(
                                $"Upload summary — Files: {total}, Success: {success}, Errors: {error}");
                        }
                        else
                        {
                            _logger.LogWarning("No folder path specified in configuration.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in ContainerUploadBackgroundService");
                }

                await Task.Delay(_interval, stoppingToken);
            }

            _logger.LogInformation("ContainerUploadBackgroundService is stopping.");
        }
    }
}
