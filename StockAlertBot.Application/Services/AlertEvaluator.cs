using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using StockAlertBot.Application.Interfaces;
using StockAlertBot.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace StockAlertBot.Application.Services
{
    public class AlertEvaluator : IAlertEvaluator
    {
    private readonly IStockAlertRepository _db;
    private readonly ILogger<AlertEvaluator> _logger;

    public AlertEvaluator(
         IStockAlertRepository db,
        ILogger<AlertEvaluator> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task EvaluateAsync(string symbol, decimal price, Market market)
    {
        var alerts = await _db.GetActiveAlertsAsync(symbol, market);
        foreach (var alert in alerts)
        {
            bool isTriggered =
                alert.Condition == AlertCondition.GreaterThan
                    ? price >= alert.TargetPrice
                    : price <= alert.TargetPrice;

            if (!isTriggered)
                continue;

            alert.IsTriggered = true;
            alert.TriggeredAt = DateTime.UtcNow;

            _logger.LogInformation(
                "Alert triggered: {Symbol} {Condition} {Target} @ {Price}",
                symbol,
                alert.Condition,
                alert.TargetPrice,
                price);

            // reuse your existing notification logic here
        }

        await _db.SaveChangesAsync();
    }
    }
}