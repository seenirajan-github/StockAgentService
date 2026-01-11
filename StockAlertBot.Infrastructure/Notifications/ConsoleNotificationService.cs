using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using StockAlertBot.Application.Interfaces;
using StockAlertBot.Domain.Entities;
using StockAlertBot.Domain.Enums;

namespace StockAlertBot.Infrastructure.Notifications
{
    public class ConsoleNotificationService : INotificationChannel
    {
        private readonly ILogger<ConsoleNotificationService> _logger;

        public ConsoleNotificationService(ILogger<ConsoleNotificationService> logger)
        {
            _logger = logger;
        }

        public NotificationChannelType ChannelName => NotificationChannelType.Console;

        public Task SendAsync(Notification notification)
        {
            _logger.LogInformation(
                "📢 ALERT TRIGGERED | AlertId={AlertId} | Channel=Console",
                notification.AlertId
            );

            return Task.CompletedTask;
        }
    }
}