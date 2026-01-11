using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using StockAlertBot.Infrastructure.Zerodha;
using StockAlertBot.Application.Interfaces;
using StockAlertBot.Infrastructure.Zerodha.WebSocket;
using StockAlertBot.Domain.Enums;
using StockAlertBot.Infrastructure.Zerodha.Instrument;


namespace StockAlertBot.Infrastructure.InfraServices
{
    public class ZerodhaStockPriceService : IStockPriceService
    {
        private readonly HttpClient _httpClient;
    private readonly IConfiguration _config;
private readonly IZerodhaAuthService _authService;
    private readonly ZerodhaInstrumentCache _instrumentCache;

    public ZerodhaStockPriceService(HttpClient httpClient, IConfiguration config,IZerodhaAuthService authService,
        ZerodhaInstrumentCache instrumentCache)
    {
        _httpClient = httpClient;
        _config = config;
        _authService=authService;
        _instrumentCache=instrumentCache;
        _httpClient.BaseAddress = new Uri("https://api.kite.trade/");
    }

    public async Task<decimal> GetCurrentPriceAsync(string symbol, Market market)
    {
         var session = await _authService.GetValidSessionAsync();

    _httpClient.DefaultRequestHeaders.Clear();
    _httpClient.DefaultRequestHeaders.Add("X-Kite-Version", "3");
    _httpClient.DefaultRequestHeaders.Add(
        "Authorization",
        $"token {_config["Zerodha:ApiKey"]}:{session.AccessToken}");
        // symbol example: "NSE:TCS"
        if (!_instrumentCache.TryGetSymbolToken(symbol, market, out var token))
        {
    throw new Exception($"Instrument token not found for {symbol}");
        }

        var instrument =
    ZerodhaInstrumentFormatter.ToQuoteSymbol(symbol, market);
        // var request = new HttpRequestMessage(
        //     HttpMethod.Get,
        //     $"{_config["Zerodha:BaseUrl"]}/quote/ltp?i={instrument}");

        // request.Headers.Authorization =
        //     new AuthenticationHeaderValue(
        //         "token",
        //         $"{_config["Zerodha:ApiKey"]}:{_config["Zerodha:AccessToken"]}");
Console.WriteLine($"[Zerodha] Fetching price for {instrument}");

        var response = await _httpClient.GetAsync($"quote/ltp?i={instrument}");
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);

        var price = doc.RootElement
            .GetProperty("data")
            .GetProperty(instrument)
            .GetProperty("last_price")
            .GetDecimal();
Console.WriteLine($"[Zerodha] {instrument} price fetched: {price}");

        return price;
    }
    }
}