using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StockAlertBot.Application.Interfaces;
using StockAlertBot.Domain.Entities;
using StockAlertBot.Domain.Enums;
using StockAlertBot.Infrastructure.Data;

namespace StockAlertBot.Infrastructure.Notifications
{
    public class NotificationQueue : INotificationQueue
    {
        private readonly StockAlertDbContext _db;
        private readonly ILogger<NotificationQueue> _logger;

        public NotificationQueue(StockAlertDbContext db, ILogger<NotificationQueue> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task QueueAsync(int alertId)
        {
            foreach (var channel in new[]
    {
        NotificationChannelType.Console,
        NotificationChannelType.WhatsApp
    }){var exists = await _db.Notifications.AnyAsync(
                x => x.AlertId == alertId && x.Channel == channel);

            if (exists)
                continue;

            _db.Notifications.Add(new Notification
            {
                AlertId = alertId,
                Channel = channel,
                Status = "Pending"
            });
            await _db.SaveChangesAsync();

            _logger.LogInformation(
                "🕒 Notification queued | AlertId={AlertId}",
                alertId
            );}
            
        }
    }
}