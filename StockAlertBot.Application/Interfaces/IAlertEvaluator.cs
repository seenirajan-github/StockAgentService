using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using StockAlertBot.Domain.Enums;

namespace StockAlertBot.Application.Interfaces
{
    public interface IAlertEvaluator
    {
        Task EvaluateAsync(string symbol, decimal price, Market market);
    }
}