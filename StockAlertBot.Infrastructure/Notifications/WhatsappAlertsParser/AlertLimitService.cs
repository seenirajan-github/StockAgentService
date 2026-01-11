using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using StockAlertBot.Application.Interfaces.WhatsAppInterfaces;
using StockAlertBot.Infrastructure.Data;

namespace StockAlertBot.Infrastructure.Notifications.WhatsappAlertsParser
{
    public class AlertLimitService : IAlertLimitService
    {
        private const int FreeLimitPerDay = 2;

        private readonly StockAlertDbContext _db;

        public AlertLimitService(StockAlertDbContext db)
        {
            _db = db;
        }

        public async Task<bool> CanCreateAlertAsync(string phoneNumber)
        {
            var today = DateTime.UtcNow.Date;

            var count = await _db.StockAlerts.CountAsync(x =>
                x.PhoneNumber == phoneNumber &&
                x.CreatedAt >= today);

            return count < FreeLimitPerDay;
        }
    }
}