using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StockAlertBot.Domain.Entities
{
    public class WhatsAppUser
    {
        public int Id { get; set; }

        public string PhoneNumber { get; set; } = default!;

        public bool IsSubscribed { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime LastSeenAt { get; set; } = DateTime.UtcNow;
    }
}