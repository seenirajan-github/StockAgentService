using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StockAlertBot.Infrastructure.Zerodha.WebSocket
{
    public class ZerodhaBinaryTickParser
    {
        public static IEnumerable<ZerodhaTick> Parse(byte[] buffer, int length)
    {
        var ticks = new List<ZerodhaTick>();

        int offset = 0;

        while (offset + 8 <= length)
        {
            var instrumentToken =
                BitConverter.ToInt32(buffer, offset);

            var ltpPaise =
                BitConverter.ToInt32(buffer, offset + 4);

            ticks.Add(new ZerodhaTick
            {
                InstrumentToken = instrumentToken,
                LastPrice = ltpPaise / 100m,
                Timestamp = DateTime.UtcNow
            });

            offset += 8;
        }

        return ticks;
    }
    }
}