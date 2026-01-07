using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using StockAlertBot.Application.Interfaces;
using StockAlertBot.Domain.Entities;

namespace StockAlertBot.Infrastructure.Notifications
{
    public class ConsoleNotificationService : INotificationService
    {
        public Task NotifyAsync(StockAlert alert, decimal price)
    {
        Console.WriteLine(
            $"[NOTIFY] {alert.StockSymbol} hit {price}. Target: {alert.TargetPrice}");

        return Task.CompletedTask;
    }
    }
}