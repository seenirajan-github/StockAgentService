using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using StockAlertBot.Domain.Entities;

namespace StockAlertBot.Application.Interfaces
{
    public interface INotificationService
    {
        Task NotifyAsync(StockAlert alert, decimal triggeredPrice);
    }
}