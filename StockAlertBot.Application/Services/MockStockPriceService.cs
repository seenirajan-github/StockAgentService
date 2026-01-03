using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using StockAlertBot.Application.Interfaces;

namespace StockAlertBot.Application.Services
{
    public class MockStockPriceService : IStockPriceService
    {
        private static readonly Random _random = new();

    public Task<decimal> GetCurrentPriceAsync(string symbol)
    {
        var price = _random.Next(100, 500);
        return Task.FromResult((decimal)price);
    }
    }
}