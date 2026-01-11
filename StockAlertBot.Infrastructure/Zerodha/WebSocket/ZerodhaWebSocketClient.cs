using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace StockAlertBot.Infrastructure.Zerodha.WebSocket
{
    public class ZerodhaWebSocketClient
    {
        private readonly ILogger<ZerodhaWebSocketClient> _logger;
private readonly IWebSocketHealthWriter _health;
    private ClientWebSocket _socket = new();

    public ZerodhaWebSocketClient(IWebSocketHealthWriter health, ILogger<ZerodhaWebSocketClient> logger)
    {
        _health=health;
        _logger = logger;
    }

    public async Task ConnectAsync(string apiKey, string accessToken, CancellationToken ct)
    {
        var url = $"wss://ws.kite.trade?api_key={apiKey}&access_token={accessToken}";

        _logger.LogInformation("Connecting to Zerodha WebSocket");

        await _socket.ConnectAsync(new Uri(url), ct);

        _logger.LogInformation("Zerodha WebSocket connected");
        _health.MarkConnected();
    }

    public async Task SubscribeAsync(IEnumerable<long> instrumentTokens, CancellationToken ct)
    {
        var payload = new
        {
            a = "subscribe",
            v = instrumentTokens
        };

        var json = JsonSerializer.Serialize(payload);
        var bytes = Encoding.UTF8.GetBytes(json);

        await _socket.SendAsync(bytes, WebSocketMessageType.Text, true, ct);

        _logger.LogInformation(
            "Subscribed to {Count} instruments",
            instrumentTokens.Count());
    }

    public async Task ReceiveAsync(
        Func<ZerodhaTick, Task> onTick,
        CancellationToken ct)
    {
        var buffer = new byte[4096];

        while (!ct.IsCancellationRequested && _socket.State == WebSocketState.Open)
        {
            var result = await _socket.ReceiveAsync(buffer, ct);

            if (result.MessageType == WebSocketMessageType.Close)
            {
                _logger.LogWarning("Zerodha WebSocket closed by server");
                _health.MarkDisconnected();
                break;
            }

            // NOTE: Zerodha actually sends binary ticks.
            
            if (result.MessageType == WebSocketMessageType.Binary)
{
    var ticks = ZerodhaBinaryTickParser.Parse(buffer, result.Count);

    foreach (var tick in ticks)
    {
        await onTick(tick);
        _health.MarkTickReceived();
    }
}
        }
    }
    }
}