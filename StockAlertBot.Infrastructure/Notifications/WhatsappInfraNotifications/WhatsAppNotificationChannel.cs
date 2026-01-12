using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StockAlertBot.Application.Interfaces;
using StockAlertBot.Application.Interfaces.WhatsAppInterfaces;
using StockAlertBot.Domain.Entities;
using StockAlertBot.Domain.Enums;
using StockAlertBot.Infrastructure.Data;

namespace StockAlertBot.Infrastructure.Notifications.WhatsappInfraNotifications
{
    public class WhatsAppNotificationChannel : INotificationChannel
    {
        private readonly StockAlertDbContext _db;
        private readonly IWhatsAppSender _sender;
        private readonly ILogger<WhatsAppNotificationChannel> _logger;

        public WhatsAppNotificationChannel(
            StockAlertDbContext db,
            IWhatsAppSender sender,
            ILogger<WhatsAppNotificationChannel> logger)
        {
            _db = db;
            _sender = sender;
            _logger = logger;
        }

        public NotificationChannelType ChannelName => NotificationChannelType.WhatsApp;

        public async Task SendAsync(Notification notification)
        {
            var alert = await _db.StockAlerts
                .AsNoTracking()
                .FirstAsync(x => x.Id == notification.AlertId);

            var message =
$@"📢 *ALERT TRIGGERED*

Stock: {alert.StockSymbol}
Condition: {alert.Condition}
Target: {alert.TargetPrice}

Stay sharp 📈";

            await _sender.SendTextAsync(alert.PhoneNumber, message);

            _logger.LogInformation(
                "📤 WhatsApp alert sent | AlertId={AlertId} | Phone={Phone}",
                alert.Id,
                alert.PhoneNumber);
        }
    }
}