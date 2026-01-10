using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using StockAlertBot.Application.Interfaces;

namespace StockAlertBot.Infrastructure.Zerodha.WebSocket
{
    public class ZerodhaWebSocketHealth : IWebSocketHealth, IWebSocketHealthWriter
    {
        private readonly ILogger<ZerodhaWebSocketHealth> _logger;

    private volatile bool _isConnected;
    private DateTime _lastTickAt;

    public ZerodhaWebSocketHealth(
        ILogger<ZerodhaWebSocketHealth> logger)
    {
        _logger = logger;
    }

    public void MarkConnected()
    {
        _isConnected = true;
        _logger.LogInformation("[WS-HEALTH] Zerodha WebSocket marked CONNECTED");
    }

    public void MarkDisconnected()
    {
        _isConnected = false;
        _logger.LogWarning("[WS-HEALTH] Zerodha WebSocket marked DISCONNECTED");
    }

    public void MarkTickReceived()
    {
        _lastTickAt = DateTime.UtcNow;
    }

    public bool IsHealthy()
    {
        if (!_isConnected)
            return false;

        // If no ticks in last 10 seconds, consider unhealthy
        var healthy =
            (DateTime.UtcNow - _lastTickAt) < TimeSpan.FromSeconds(10);

        if (!healthy)
        {
            _logger.LogWarning(
                "[WS-HEALTH] No ticks received in last 10s → treating WS as UNHEALTHY");
        }

        return healthy;
    }
    }
}