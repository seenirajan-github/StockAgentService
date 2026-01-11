using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using StockAlertBot.Domain.Enums;

namespace StockAlertBot.Application.DTOs
{
    public class CreateAlertRequest
    {
    public string StockSymbol { get; set; } = default!;
    public decimal TargetPrice { get; set; }
    public AlertCondition Condition { get; set; } = default!;
    public string PhoneNumber { get; set; } = default!;
    public Market? Market { get; set; }
    }
}