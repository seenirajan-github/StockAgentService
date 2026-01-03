using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StockAlertBot.Application.DTOs
{
    public class AlertResponse
    {
        public int Id { get; set; }
    public string StockSymbol { get; set; } = default!;
    public decimal TargetPrice { get; set; }
    public string Condition { get; set; } = default!;
    public bool IsActive { get; set; }
    public bool IsTriggered { get; set; }
    public DateTime CreatedAt { get; set; }
    }
}