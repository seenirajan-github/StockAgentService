using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using StockAlertBot.Application.Interfaces;

namespace StockAlertBot.Application.Services
{
    public class StockAlertProcessor : IStockAlertProcessor
    {
        private readonly IStockPriceService _priceService;
        private readonly IStockAlertRepository _repository;

    public StockAlertProcessor(
         IStockAlertRepository repository,
        IStockPriceService priceService)
    {
        _repository = repository;
        _priceService = priceService;
    }
    public async Task ProcessAlertsAsync()
    {
        var alerts = await _repository.GetActiveAlertsAsync();

        foreach (var alert in alerts)
        {
            var currentPrice =
                await _priceService.GetCurrentPriceAsync(alert.StockSymbol);

            var isTriggered = alert.Condition switch
            {
                ">" => currentPrice > alert.TargetPrice,
                "<" => currentPrice < alert.TargetPrice,
                _ => false
            };

            if (isTriggered)
            {
                alert.IsTriggered = true;
                alert.TriggeredAt = DateTime.UtcNow;
            }
        }

        await _repository.SaveChangesAsync();
    }
    }
}