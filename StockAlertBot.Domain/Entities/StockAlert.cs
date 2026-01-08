using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StockAlertBot.Domain.Entities
{
    public class StockAlert
    {
        public int Id { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;
        public string StockSymbol { get; set; } = string.Empty;
        public string Condition { get; set; } = string.Empty; // ABOVE / BELOW
        public decimal TargetPrice { get; set; }
        public bool IsTriggered { get; set; }
         public bool IsActive { get; set; } = true;
        //public bool Symbol { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
         public DateTime? TriggeredAt { get; set; }
         public string Market { get; set; } = "NSE"; // NSE | BSE | US

    }
}