using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using StockAlertBot.Application.Interfaces;
using StockAlertBot.Infrastructure.Data;

namespace StockAlertBot.Infrastructure.BackgroundJobs
{
    public class NotificationWorker : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<NotificationWorker> _logger;

        public NotificationWorker(
            IServiceScopeFactory scopeFactory,
            ILogger<NotificationWorker> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("🚀 NotificationWorker started");

            while (!stoppingToken.IsCancellationRequested)
            {
                using var scope = _scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<StockAlertDbContext>();
                var channels = scope.ServiceProvider.GetServices<INotificationChannel>();

                var pending = await db.Notifications
                    .Where(x => x.Status == "Pending" && x.RetryCount < 5)
                    .OrderBy(x => x.CreatedAt)
                    .Take(10)
                    .ToListAsync(stoppingToken);

                foreach (var notification in pending)
                {
                    var channel = channels.First(c => c.ChannelName == notification.Channel);

                    try
                    {
                        await channel.SendAsync(notification);

                        notification.Status = "Sent";
                        notification.LastAttemptAt = DateTime.UtcNow;

                        _logger.LogInformation(
                            "✅ Notification sent | AlertId={AlertId}",
                            notification.AlertId
                        );
                    }
                    catch (Exception ex)
                    {
                        notification.Status = "Failed";
                        notification.RetryCount++;
                        notification.LastAttemptAt = DateTime.UtcNow;
                        notification.ErrorMessage = ex.Message;

                        _logger.LogError(
                            ex,
                            "❌ Notification failed | AlertId={AlertId} | Retry={Retry}",
                            notification.AlertId,
                            notification.RetryCount
                        );
                    }
                }

                await db.SaveChangesAsync(stoppingToken);
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }
    }
}