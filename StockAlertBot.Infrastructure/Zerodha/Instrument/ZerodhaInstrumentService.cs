using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using StockAlertBot.Application.Interfaces;
using StockAlertBot.Domain.Entities;
using StockAlertBot.Infrastructure.Data;

namespace StockAlertBot.Infrastructure.Zerodha.Instrument
{
    public class ZerodhaInstrumentService
    {
         private readonly StockAlertDbContext _db;
    private readonly IZerodhaAuthService _auth;

    public ZerodhaInstrumentService(StockAlertDbContext db, IZerodhaAuthService auth)
    {
        _db = db;
        _auth = auth;
    }

    public async Task RefreshAsync()
    {
        var token = await _auth.GetValidAccessTokenAsync();
        using var http = new HttpClient();

        http.DefaultRequestHeaders.Add("Authorization", $"token {token}");

        var csv = await http.GetStringAsync("https://api.kite.trade/instruments");

        var lines = csv.Split('\n').Skip(1);

        _db.ZerodhaInstruments.RemoveRange(_db.ZerodhaInstruments);

        foreach (var line in lines)
        {
            var cols = line.Split(',');

            if (cols.Length < 12 || cols[11] != "NSE") continue;

            _db.ZerodhaInstruments.Add(new ZerodhaInstrument
            {
                InstrumentToken = long.Parse(cols[0]),
                TradingSymbol = cols[2],
                Exchange = cols[11]
            });
        }

        await _db.SaveChangesAsync();
    }
    }
}