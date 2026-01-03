using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using StockAlertBot.Domain.Entities;

namespace StockAlertBot.Application.Interfaces
{
    public interface IStockAlertRepository
    {
        Task AddAsync(StockAlert alert);
    Task<List<StockAlert>> GetAllAsync();
    Task<List<StockAlert>> GetActiveAlertsAsync();
    Task SaveChangesAsync();
    }
}