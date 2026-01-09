using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StockAlertBot.Application.Interfaces;
using StockAlertBot.Infrastructure.Data;
using StockAlertBot.Infrastructure.Zerodha.WebSocket;

namespace StockAlertBot.Infrastructure.InfraServices
{
    public class ZerodhaTickDispatcher
    {
        private readonly StockAlertDbContext _db;
    private readonly ILogger<ZerodhaTickDispatcher> _logger;
    private readonly IStockPriceService _stockPriceService;

    public ZerodhaTickDispatcher(
        StockAlertDbContext db,
        IStockPriceService stockPriceService,
        ILogger<ZerodhaTickDispatcher> logger)
    {
        _db = db;
        _stockPriceService = stockPriceService;
        _logger = logger;
    }

    public async Task DispatchAsync(ZerodhaTick tick)
    {
        var instrument = await _db.ZerodhaInstruments
            .Where(x => x.InstrumentToken == tick.InstrumentToken)
            .Select(x => x.TradingSymbol)
            .FirstOrDefaultAsync();

        if (instrument == null)
            return;

        _logger.LogTrace(
            "Dispatching tick: {Symbol} {Price}",
            instrument,
            tick.LastPrice);

        // 🔥 THIS IS THE KEY PART
        // Reuse existing alert logic (NO changes)

        // await _stockPriceService.ProcessPriceAsync(
        //     symbol: instrument,
        //     price: tick.LastPrice,
        //     market: Market.NSE);
    }
    }
}