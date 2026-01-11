using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using StockAlertBot.Domain.Enums;

namespace StockAlertBot.Infrastructure.Zerodha.Instrument
{
    public class ZerodhaInstrumentFormatter
    {
        public static string ToQuoteSymbol(
        string symbol,
        Market market)
    {
        return market switch
        {
            Market.NSE => $"NSE:{symbol}",
            Market.BSE => $"BSE:{symbol}",
            _ => throw new NotSupportedException(
                $"Market {market} not supported by Zerodha")
        };
    }
    }
}