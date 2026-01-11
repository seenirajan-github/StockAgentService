using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using StockAlertBot.Domain.Enums;

namespace StockAlertBot.Application.WhatsappAlertsParsing
{
    public class ParsedAlertRequest
    {
        public string StockSymbol { get; set; } = default!;
        public AlertCondition Condition { get; set; } 
        public decimal TargetPrice { get; set; }
    }
}