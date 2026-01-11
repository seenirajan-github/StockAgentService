using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using StockAlertBot.Application.Interfaces;
using StockAlertBot.Domain.Entities;
using StockAlertBot.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using StockAlertBot.Domain.Enums;

namespace StockAlertBot.Infrastructure.Repositories
{
    public class StockAlertRepository : IStockAlertRepository
    {
        private readonly StockAlertDbContext _db;

    public StockAlertRepository(StockAlertDbContext db)
    {
        _db = db;
    }

    public async Task AddAsync(StockAlert alert)
    {
        _db.StockAlerts.Add(alert);
        await _db.SaveChangesAsync();
    }

    public async Task<List<StockAlert>> GetAllAsync()
    {
        return await _db.StockAlerts
            .AsNoTracking()
            .ToListAsync();
    }
     public Task<List<StockAlert>> GetActiveAlertsAsync()
    {
        return _db.StockAlerts
            .Where(a => !a.IsTriggered)
            .ToListAsync();
    }
    public async Task<List<StockAlert>> GetActiveAlertsAsync(
    string symbol,
    Market market)
    {
    return await _db.StockAlerts
        .Where(a =>
            a.IsActive &&
            !a.IsTriggered &&
            a.StockSymbol == symbol &&
            a.Market == market)
        .ToListAsync();
    }

    public async Task SaveChangesAsync()
    {
        await _db.SaveChangesAsync();
    }
    }
}