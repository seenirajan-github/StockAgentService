using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using StockAlertBot.Infrastructure.Data;

namespace StockAlertBot.Infrastructure.Zerodha.WebSocket
{
    public class ZerodhaInstrumentCache
    {
     private readonly Dictionary<long, string> _map = new();
    private readonly ILogger<ZerodhaInstrumentCache> _logger;

    public ZerodhaInstrumentCache(
        IServiceScopeFactory scopeFactory,
        ILogger<ZerodhaInstrumentCache> logger)
    {
        _logger = logger;

        // ✅ Create a scope manually inside singleton
        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider
            .GetRequiredService<StockAlertDbContext>();

        foreach (var item in db.ZerodhaInstruments)
        {
            _map[item.InstrumentToken] = item.TradingSymbol;
        }

        _logger.LogInformation(
            "Zerodha instrument cache loaded: {Count} symbols",
            _map.Count);
    }

    public bool TryGetSymbol(long token, out string symbol)
        => _map.TryGetValue(token, out symbol!);
    }
}