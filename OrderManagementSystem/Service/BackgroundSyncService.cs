using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OrderManagementSystem.ViewModel;

public class BackgroundSyncService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<BackgroundSyncService> _logger;
    private readonly TimeSpan _syncInterval = TimeSpan.FromSeconds(30); // adjust interval as needed

    public BackgroundSyncService(IServiceProvider serviceProvider, ILogger<BackgroundSyncService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("BackgroundSyncService is starting.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                // Create a scope to get your ViewModel (or a dedicated sync service) from DI.
                using (var scope = _serviceProvider.CreateScope())
                {
                    var customersViewModel = scope.ServiceProvider.GetRequiredService<CustomersViewModel>();
                    await customersViewModel.ProcessQueueAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing sync queue.");
            }

            // Wait for the next sync interval or until cancellation is requested.
            await Task.Delay(_syncInterval, stoppingToken);
        }

        _logger.LogInformation("BackgroundSyncService is stopping.");
    }
}
