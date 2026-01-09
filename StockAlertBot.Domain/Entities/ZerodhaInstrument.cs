using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StockAlertBot.Domain.Entities
{
    public class ZerodhaInstrument
    {
         public int Id { get; set; }
    public string TradingSymbol { get; set; } = null!;
    public string Exchange { get; set; } = null!;
    public long InstrumentToken { get; set; }
    }
}