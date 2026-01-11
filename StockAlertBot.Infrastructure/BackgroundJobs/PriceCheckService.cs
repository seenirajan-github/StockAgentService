using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using StockAlertBot.Infrastructure.Data;
using StockAlertBot.Application.Services;
using StockAlertBot.Domain.Entities;
using Microsoft.EntityFrameworkCore.Sqlite;
using StockAlertBot.Domain.Enums;

namespace StockAlertBot.Infrastructure.BackgroundJobs
{
    public class PriceCheckService : BackgroundService
    {
         private readonly IServiceScopeFactory _scopeFactory;

        public PriceCheckService(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        // SQl-Server code
        // protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        // {
        //     while (!stoppingToken.IsCancellationRequested)
        //     {
        //         using var scope = _scopeFactory.CreateScope();

        //         var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        //         var stockService = scope.ServiceProvider.GetRequiredService<StockPriceService>();
        //         var whatsapp = scope.ServiceProvider.GetRequiredService<WhatsAppService>();

        //         var alerts = await db.StockAlerts
        //             .Where(a => !a.IsTriggered)
        //             .ToListAsync(stoppingToken);

        //         foreach (var alert in alerts)
        //         {
        //             var price = await stockService.GetPriceAsync(alert.StockSymbol);

        //             if (ShouldTrigger(alert, price))
        //             {
        //                 await whatsapp.SendMessageAsync(
        //                     alert.PhoneNumber,
        //                     $"🚨 {alert.StockSymbol} is now {price}");

        //                 alert.IsTriggered = true;
        //             }
        //         }

        //         await db.SaveChangesAsync(stoppingToken);
        //         await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
        //     }
        // }
protected override async Task ExecuteAsync(CancellationToken stoppingToken)
{
    while (!stoppingToken.IsCancellationRequested)
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<StockAlertDbContext>();

        var activeAlerts = await db.StockAlerts
            .AsNoTracking()
            .Where(a => a.IsActive)
            .ToListAsync(stoppingToken);

        // process alerts here

        await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
    }
}
        private static bool ShouldTrigger(StockAlert alert, decimal price)
        {
            return alert.Condition == AlertCondition.GreaterThan
                ? price > alert.TargetPrice
                : price < alert.TargetPrice;
        }
    }
}