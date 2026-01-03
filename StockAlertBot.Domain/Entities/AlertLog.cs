using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StockAlertBot.Domain.Entities
{
    public class AlertLog
    {
         public int Id { get; set; }

        public int StockAlertId { get; set; }

        public string Message { get; set; } = string.Empty;

        public DateTime TriggeredAt { get; set; } = DateTime.UtcNow;
    }
}