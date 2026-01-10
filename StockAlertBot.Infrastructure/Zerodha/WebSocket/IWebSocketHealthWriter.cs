using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StockAlertBot.Infrastructure.Zerodha.WebSocket
{
    public interface IWebSocketHealthWriter
    {
        void MarkConnected();
    void MarkDisconnected();
    void MarkTickReceived();
    }
}