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
private readonly INotificationQueue _notificationqueue;
    public AlertEvaluator(
         IStockAlertRepository db,
        ILogger<AlertEvaluator> logger, INotificationQueue queue)
    {
        _db = db;
        _logger = logger;
        _notificationqueue=queue;
    }

    public async Task EvaluateAsync(string symbol, decimal price, Market market)
    {
        var alerts = await _db.GetActiveAlertsAsync(symbol, market);
        var triggeredAlerts = new List<int>();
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
            triggeredAlerts.Add(alert.Id);

            _logger.LogInformation(
                "Alert triggered: {Symbol} {Condition} {Target} @ {Price}",
                symbol,
                alert.Condition,
                alert.TargetPrice,
                price);

            // reuse your existing notification logic here
        }

        await _db.SaveChangesAsync();
        foreach(var id in triggeredAlerts)
        {await _notificationqueue.QueueAsync(id);}
        
    }
    }
}