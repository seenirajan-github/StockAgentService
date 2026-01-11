using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using StockAlertBot.Application.Interfaces;
using StockAlertBot.Domain.Enums;
using StockAlertBot.Infrastructure.Zerodha.WebSocket;

namespace StockAlertBot.Infrastructure.Services
{
    public class MarketResolver : IMarketResolver
    {
        private readonly ZerodhaInstrumentCache _instrumentCache;

    public MarketResolver(ZerodhaInstrumentCache instrumentCache)
    {
        _instrumentCache = instrumentCache;
    }

    public Market Resolve(string symbol)
    {
        // Prefer NSE first (business choice – can be changed)
        if (_instrumentCache.Exists(symbol, Market.NSE))
            return Market.NSE;

        if (_instrumentCache.Exists(symbol, Market.BSE))
            return Market.BSE;

        throw new InvalidOperationException(
            $"Symbol '{symbol}' not found in NSE or BSE instrument master");
    }
    }
}