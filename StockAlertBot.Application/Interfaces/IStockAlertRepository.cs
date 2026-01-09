using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using StockAlertBot.Domain.Entities;
using StockAlertBot.Domain.Enums;

namespace StockAlertBot.Application.Interfaces
{
    public interface IStockAlertRepository
    {
    Task AddAsync(StockAlert alert);
    Task<List<StockAlert>> GetAllAsync();
    Task<List<StockAlert>> GetActiveAlertsAsync();
    Task SaveChangesAsync();
    Task<List<StockAlert>> GetActiveAlertsAsync(
    string symbol,
    Market market);

    }
}