using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using StockAlertBot.Application.Interfaces;
using StockAlertBot.Domain.Entities;
using StockAlertBot.Domain.Enums;

namespace StockAlertBot.Application.Services
{
    public class StockAlertProcessor : IStockAlertProcessor
    {
        private readonly IStockAlertRepository _repository;
        private readonly IStockPriceService _priceService;
        private readonly INotificationService _notificationService;
        private readonly IWebSocketHealth _wsHealth;
        private readonly IAlertEvaluator _alertevaluator;
        private readonly ILogger _logger;
        public StockAlertProcessor(
            IStockAlertRepository repository,
            IStockPriceService priceService, ILogger<StockAlertProcessor> logger, INotificationService notificationService, IWebSocketHealth health,
            IAlertEvaluator alertEvaluator)
        {
            _repository = repository;
            _priceService = priceService;
            _notificationService = notificationService;
            _wsHealth = health;
            _logger = logger;
            _alertevaluator = alertEvaluator;
        }

        public async Task ProcessAlertsAsync()
        {
            // 1. Fetch all active, non-triggered alerts
            var alerts = await _repository.GetAllAsync();
            var activeAlerts = alerts
                .Where(a => a.IsActive && !a.IsTriggered)
                .ToList();
            Console.WriteLine("=== Stock Symbols in DB ===");

            foreach (var alert in activeAlerts)
            {
                Console.WriteLine(alert.StockSymbol);
            }
            if (!activeAlerts.Any())
                return;

            // 2. Group alerts by Symbol
            var alertsBySymbol = activeAlerts
                .GroupBy(a => a.StockSymbol)
                .ToDictionary(g => g.Key, g => g.ToList());

            // 3. Fetch price ONCE per symbol
            var pricesBySymbol = new Dictionary<string, decimal>();

            foreach (var alertGroup in activeAlerts.GroupBy(a => a.StockSymbol))
            {
                var alert = alertGroup.First();
                try
                {
                    if (alert.Market == Market.NSE && _wsHealth.IsHealthy())
                    {
                        _logger.LogInformation(
                            "[Processor] Skipping REST polling for {Symbol} (WS healthy)",
                            alert.StockSymbol);

                        continue;
                    }

                    _logger.LogInformation(
                        "[Processor] Using REST polling for {Market}:{Symbol}",
                        alert.Market,
                        alert.StockSymbol);
                    pricesBySymbol[alert.StockSymbol] = await _priceService.GetCurrentPriceAsync(alert.StockSymbol, alert.Market);
                    Console.WriteLine($"[Processor] {alert.Market}:{alert.StockSymbol} price fetched: {pricesBySymbol[alert.StockSymbol]}");
                    
                    if (!pricesBySymbol.TryGetValue(alert.StockSymbol, out var currentPrice))
                        continue; // skip if price unavailable
                    if (IsTriggered(alert, currentPrice))
                    {
                        alert.IsTriggered = true;
                        alert.TriggeredAt = DateTime.UtcNow;
                        await _notificationService.NotifyAsync(alert, currentPrice);
                        await _alertevaluator.EvaluateAsync(
            alert.StockSymbol,
            currentPrice, alert.Market
            );
                        Console.WriteLine(
                            $"[Processor] Alert {alert.Id} TRIGGERED for {alert.StockSymbol} at {currentPrice}");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[Processor] Failed to fetch price for {alert.Market}:{alert.StockSymbol}: {ex.Message}");
                }
            }

            // 4. Evaluate alerts using cached prices
            // foreach (var (symbol, symbolAlerts) in alertsBySymbol)
            // {
            //     if (!pricesBySymbol.TryGetValue(symbol, out var currentPrice))
            //         continue; // skip if price unavailable

            //     foreach (var alert in symbolAlerts)
            //     {
            //         if (IsTriggered(alert, currentPrice))
            //         {
            //             alert.IsTriggered = true;
            //             alert.TriggeredAt = DateTime.UtcNow;
            //             await _notificationService.NotifyAsync(alert, currentPrice);
            //             Console.WriteLine(
            //                 $"[Processor] Alert {alert.Id} TRIGGERED for {symbol} at {currentPrice}");
            //         }
            //     }
            // }

            // // 5. Persist updates
            // await _repository.SaveChangesAsync();
        }

        private static bool IsTriggered(StockAlert alert, decimal currentPrice)
        {
            return alert.Condition switch
            {
                AlertCondition.GreaterThan => currentPrice > alert.TargetPrice,
                AlertCondition.LessThan => currentPrice < alert.TargetPrice,
                _ => false
            };
        }
    }
}