using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using StockAlertBot.Domain.Enums;

namespace StockAlertBot.Domain.Entities
{
    public class Notification
    {
        public int Id { get; set; }

        public int AlertId { get; set; }

        public NotificationChannelType Channel { get; set; } // Console, WhatsApp, SMS

        public string Status { get; set; } = "Pending"; // Pending, Sent, Failed

        public int RetryCount { get; set; }

        public DateTime? LastAttemptAt { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public string? ErrorMessage { get; set; }
    }
}