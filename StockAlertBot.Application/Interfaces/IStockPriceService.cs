using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using StockAlertBot.Domain.Enums;

namespace StockAlertBot.Application.Interfaces
{
    public interface IStockPriceService
    {
    Task<decimal> GetCurrentPriceAsync(string symbol, Market market);
        
    }
}