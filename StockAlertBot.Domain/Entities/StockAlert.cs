using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using StockAlertBot.Domain.Enums;

namespace StockAlertBot.Domain.Entities
{
    public class StockAlert
    {
        public int Id { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;
        public string StockSymbol { get; set; } = string.Empty;
        public AlertCondition Condition { get; set; } = 0; // ABOVE / BELOW
        public decimal TargetPrice { get; set; }
        public bool IsTriggered { get; set; }
         public bool IsActive { get; set; } = true;
        //public bool Symbol { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
         public DateTime? TriggeredAt { get; set; }
         public Market Market { get; set; } = 0; // NSE | BSE | US

    }
}