using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using StockAlertBot.Application.Interfaces;
namespace StockAlertBot.Infrastructure.BackgroundJobs
{
    public class StockAlertBackgroundService : BackgroundService
    {
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly TimeSpan _interval = TimeSpan.FromSeconds(30); // adjust as needed

    public StockAlertBackgroundService(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        Console.WriteLine("[BackgroundService] Started");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                // Create a DI scope for Application services
                using var scope = _scopeFactory.CreateScope();
                var processor = scope.ServiceProvider.GetRequiredService<IStockAlertProcessor>();

                await processor.ProcessAlertsAsync();

                Console.WriteLine($"[BackgroundService] Cycle completed at {DateTime.UtcNow}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[BackgroundService] Error: {ex.Message}");
            }

            await Task.Delay(_interval, stoppingToken);
        }

        Console.WriteLine("[BackgroundService] Stopped");
    }
    }
}