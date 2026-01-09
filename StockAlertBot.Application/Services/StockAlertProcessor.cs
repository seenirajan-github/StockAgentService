using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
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


    public StockAlertProcessor(
        IStockAlertRepository repository,
        IStockPriceService priceService, INotificationService notificationService)
    {
        _repository = repository;
        _priceService = priceService;
        _notificationService = notificationService;
    }

    public async Task ProcessAlertsAsync()
    {
        // 1. Fetch all active, non-triggered alerts
        var alerts = await _repository.GetAllAsync();
        var activeAlerts = alerts
            .Where(a => a.IsActive && !a.IsTriggered)
            .ToList();
Console.WriteLine("=== Stock Symbols in DB ===");

foreach (var alert in alerts)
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

        foreach (var symbol in alertsBySymbol.Keys)
        {
            try
            {
                pricesBySymbol[symbol] = await _priceService.GetCurrentPriceAsync(symbol);

                Console.WriteLine($"[Processor] {symbol} price fetched: {pricesBySymbol[symbol]}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Processor] Failed to fetch price for {symbol}: {ex.Message}");
            }
        }

        // 4. Evaluate alerts using cached prices
        foreach (var (symbol, symbolAlerts) in alertsBySymbol)
        {
            if (!pricesBySymbol.TryGetValue(symbol, out var currentPrice))
                continue; // skip if price unavailable

            foreach (var alert in symbolAlerts)
            {
                if (IsTriggered(alert, currentPrice))
                {
                    alert.IsTriggered = true;
                    alert.TriggeredAt = DateTime.UtcNow;
                    await _notificationService.NotifyAsync(alert, currentPrice);
                    Console.WriteLine(
                        $"[Processor] Alert {alert.Id} TRIGGERED for {symbol} at {currentPrice}");
                }
            }
        }

        // 5. Persist updates
        await _repository.SaveChangesAsync();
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