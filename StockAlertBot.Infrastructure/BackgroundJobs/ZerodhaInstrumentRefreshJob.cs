using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using StockAlertBot.Infrastructure.Zerodha.Instrument;

namespace StockAlertBot.Infrastructure.BackgroundJobs
{
    public class  ZerodhaInstrumentRefreshJob : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<ZerodhaInstrumentRefreshJob> _logger;

    public ZerodhaInstrumentRefreshJob(
        IServiceScopeFactory scopeFactory,
        ILogger<ZerodhaInstrumentRefreshJob> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Delay until app is fully started
        await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();

                var instrumentService =
                    scope.ServiceProvider.GetRequiredService<ZerodhaInstrumentService>();

                _logger.LogInformation("Zerodha instrument refresh started");

                await instrumentService.RefreshAsync();

                _logger.LogInformation("Zerodha instrument refresh completed");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Zerodha instrument refresh failed");
            }

            // ✅ Run once every 24 hours
            await Task.Delay(TimeSpan.FromHours(24), stoppingToken);
        }
    }
    }
}