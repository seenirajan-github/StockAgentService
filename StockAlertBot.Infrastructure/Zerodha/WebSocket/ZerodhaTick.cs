using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StockAlertBot.Infrastructure.Zerodha.WebSocket
{
    public class ZerodhaTick
    {
        public long InstrumentToken { get; set; }
    public decimal LastPrice { get; set; }
    public DateTime Timestamp { get; set; }
    }
}