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

namespace StockAlertBot.Infrastructure.InfraServices
{
    public class ZerodhaStockPriceService : IStockPriceService
    {
        private readonly HttpClient _httpClient;
    private readonly IConfiguration _config;

    public ZerodhaStockPriceService(HttpClient httpClient, IConfiguration config)
    {
        _httpClient = httpClient;
        _config = config;
    }

    public async Task<decimal> GetCurrentPriceAsync(string symbol)
    {
        // symbol example: "NSE:TCS"
        if (!ZerodhaInstrumentMap.Tokens.TryGetValue(symbol, out var token))
        {
            throw new Exception($"Instrument token not found for {symbol}");
        }

        var request = new HttpRequestMessage(
            HttpMethod.Get,
            $"{_config["Zerodha:BaseUrl"]}/quote/ltp?i={symbol}");

        request.Headers.Authorization =
            new AuthenticationHeaderValue(
                "token",
                $"{_config["Zerodha:ApiKey"]}:{_config["Zerodha:AccessToken"]}");
Console.WriteLine($"[Zerodha] Fetching price for {symbol}");

        var response = await _httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);

        var price = doc.RootElement
            .GetProperty("data")
            .GetProperty(symbol)
            .GetProperty("last_price")
            .GetDecimal();
Console.WriteLine($"[Zerodha] {symbol} price fetched: {price}");

        return price;
    }
    }
}