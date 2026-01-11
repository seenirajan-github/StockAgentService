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
        int batchSize = 1000;
int count = 0;
        var token = await _auth.GetValidAccessTokenAsync();
        using var http = new HttpClient();

        http.DefaultRequestHeaders.Add("Authorization", $"token {token}");
http.Timeout = Timeout.InfiniteTimeSpan;
        using var response = await http.GetAsync(
    "https://api.kite.trade/instruments",
    HttpCompletionOption.ResponseHeadersRead);

response.EnsureSuccessStatusCode();

using var stream = await response.Content.ReadAsStreamAsync();
using var reader = new StreamReader(stream);

string? line;
bool isHeader = true;
        _db.ZerodhaInstruments.RemoveRange(_db.ZerodhaInstruments);
await _db.SaveChangesAsync(); 
        while ((line = await reader.ReadLineAsync()) != null)
{
    if (isHeader)
    {
        isHeader = false;
        continue;
    }

    var cols = line.Split(',');

    if (cols.Length < 12 || cols[11] != "NSE")
        continue;

    _db.ZerodhaInstruments.Add(new ZerodhaInstrument
    {
        InstrumentToken = long.Parse(cols[0]),
        TradingSymbol = cols[2],
        Exchange = cols[11]
    });
     count++;
    // ✅ BATCH SAVE POINT (THIS IS THE ANSWER)
    if (count % batchSize == 0)
    {
        await _db.SaveChangesAsync();
        _db.ChangeTracker.Clear(); // 🔥 VERY IMPORTANT for memory
    }
}

        await _db.SaveChangesAsync();
        _db.ChangeTracker.Clear();
    }
    }
}