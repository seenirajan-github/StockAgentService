using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StockAlertBot.Application.DTOs
{
    public class CreateAlertRequest
    {
        public string StockSymbol { get; set; } = default!;
    public decimal TargetPrice { get; set; }
    public string Condition { get; set; } = default!;
    public string PhoneNumber { get; set; } = default!;
    }
}