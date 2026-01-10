using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StockAlertBot.Infrastructure.Zerodha.WebSocket
{
    public class ZerodhaTickThrottle
    {
        private readonly Dictionary<long, decimal> _lastPrices = new();

    public bool ShouldProcess(ZerodhaTick tick)
    {
        if (!_lastPrices.TryGetValue(tick.InstrumentToken, out var last))
        {
            _lastPrices[tick.InstrumentToken] = tick.LastPrice;
            return true;
        }

        if (last == tick.LastPrice)
            return false;

        _lastPrices[tick.InstrumentToken] = tick.LastPrice;
        return true;
    }
    }
}