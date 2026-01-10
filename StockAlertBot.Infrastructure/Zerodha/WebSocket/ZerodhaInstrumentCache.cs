using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using StockAlertBot.Domain.Enums;
using StockAlertBot.Infrastructure.Data;

namespace StockAlertBot.Infrastructure.Zerodha.WebSocket
{
    public class ZerodhaInstrumentCache
    {
     private readonly Dictionary<long, string> _tokenToSymbol = new();
private readonly Dictionary<(Market Market, string Symbol), long> _symbolToToken =
    new();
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
    var market = item.Exchange == "NSE"
        ? Market.NSE
        : Market.BSE;
    _tokenToSymbol[item.InstrumentToken] = item.TradingSymbol;
    _symbolToToken[(market,item.TradingSymbol)] = item.InstrumentToken;
}

        _logger.LogInformation(
            "Zerodha instrument cache loaded: {Count} symbols",
            _tokenToSymbol.Count);
    }

    public bool TryGetSymbol(long token, out string symbol)
        => _tokenToSymbol.TryGetValue(token, out symbol!);
    public bool TryGetSymbolToken(string symbol, Market market, out long token)
    => _symbolToToken.TryGetValue((market, symbol), out token);
public bool Exists(string symbol, Market market)
{
    return _symbolToToken.ContainsKey((market, symbol));
}

    }
}