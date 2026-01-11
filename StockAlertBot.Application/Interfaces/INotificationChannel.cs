using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using StockAlertBot.Domain.Entities;
using StockAlertBot.Domain.Enums;

namespace StockAlertBot.Application.Interfaces
{
    public interface INotificationChannel
    {
        NotificationChannelType ChannelName { get; }

        Task SendAsync(Notification notification);
    }
}