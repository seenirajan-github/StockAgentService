using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StockAlertBot.Application.Interfaces;
using StockAlertBot.Domain.Enums;
using StockAlertBot.Infrastructure.Data;
using StockAlertBot.Infrastructure.Zerodha.WebSocket;

namespace StockAlertBot.Infrastructure.Services
{
    public class ZerodhaTickDispatcher
    {private readonly ZerodhaInstrumentCache _cache;
    private readonly ZerodhaTickThrottle _throttle;
    private readonly IAlertEvaluator _alertEvaluator;
    private readonly ILogger<ZerodhaTickDispatcher> _logger;

    public ZerodhaTickDispatcher(
        ZerodhaInstrumentCache cache,
        ZerodhaTickThrottle throttle,
        IAlertEvaluator alertEvaluator,
        ILogger<ZerodhaTickDispatcher> logger)
    {
        _cache = cache;
        _throttle = throttle;
        _alertEvaluator = alertEvaluator;
        _logger = logger;
    }

    public async Task DispatchAsync(ZerodhaTick tick)
    {
        if (!_throttle.ShouldProcess(tick))
            return;

        if (!_cache.TryGetSymbol(tick.InstrumentToken, out var symbol))
            return;

        _logger.LogInformation(
            "[WS] Tick received: {Symbol} {Price}",
            symbol,
            tick.LastPrice);

        await _alertEvaluator.EvaluateAsync(
            symbol,
            tick.LastPrice,
            Market.NSE);
    }    }
}