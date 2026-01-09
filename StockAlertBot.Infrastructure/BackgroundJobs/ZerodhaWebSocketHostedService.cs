using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using StockAlertBot.Application.Interfaces;
using StockAlertBot.Infrastructure.Data;
using StockAlertBot.Infrastructure.Zerodha.WebSocket;

namespace StockAlertBot.Infrastructure.BackgroundJobs
{
    public class ZerodhaWebSocketHostedService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<ZerodhaWebSocketHostedService> _logger;

    public ZerodhaWebSocketHostedService(
        IServiceScopeFactory scopeFactory,
        ILogger<ZerodhaWebSocketHostedService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Zerodha WebSocket service starting");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();

                var auth = scope.ServiceProvider.GetRequiredService<IZerodhaAuthService>();
                var db = scope.ServiceProvider.GetRequiredService<StockAlertDbContext>();
                var wsClient = scope.ServiceProvider.GetRequiredService<ZerodhaWebSocketClient>();
                var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();

                var accessToken = await auth.GetValidAccessTokenAsync();
                var apiKey = config["Zerodha:ApiKey"];

                var tokens = db.ZerodhaInstruments
                    .Select(x => x.InstrumentToken)
                    .ToList();

                _logger.LogInformation(
                    "Preparing WebSocket subscription for {Count} instruments",
                    tokens.Count);

                await wsClient.ConnectAsync(apiKey, accessToken, stoppingToken);
                await wsClient.SubscribeAsync(tokens, stoppingToken);

                await wsClient.ReceiveAsync(
                    async tick =>
                    {
                        // 🔥 IMPORTANT
                        // DO NOT put logic here
                        // Just forward to existing alert engine

                        _logger.LogTrace(
                            "Tick received: Token={Token}, Price={Price}",
                            tick.InstrumentToken,
                            tick.LastPrice);

                        // TODO: call existing alert evaluator
                        await Task.CompletedTask;
                    },
                    stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Zerodha WebSocket failure. Reconnecting in 10 seconds");
                await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
            }
        }
    }
    }
}