using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StockAlertBot.Infrastructure.Zerodha
{
    [Obsolete("Replaced by ZerodhaInstrumentCache")]
    public class ZerodhaInstrumentMap
    {
          public static readonly Dictionary<string, int> Tokens = new()
    {
        { "NSE:TCS", 2953217 },
        { "NSE:RELIANCE", 738561 },
        { "NSE:INFY", 408065 },
        { "NSE:HDFCBANK", 341249 }
    };
    }
}