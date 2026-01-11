using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using StockAlertBot.Application.Interfaces;
using StockAlertBot.Domain.Enums;

namespace StockAlertBot.Infrastructure.InfraServices
{
    public class RealStockPriceService : IStockPriceService
    {
        private readonly HttpClient _httpClient;
    private readonly IConfiguration _config;

    public RealStockPriceService(HttpClient httpClient, IConfiguration config)
    {
        _httpClient = httpClient;
        _config = config;
    }

    public async Task<decimal> GetCurrentPriceAsync(string symbol, Market market)
    {
        var apiKey = _config["StockApi:AlphaVantageApiKey"];
        var url = $"{_config["StockApi:BaseUrl"]}?function=GLOBAL_QUOTE&symbol={symbol}&apikey={apiKey}";

        var response = await _httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);

        // Alpha Vantage JSON path: "Global Quote" -> "05. price"
        var priceStr = doc.RootElement
            .GetProperty("Global Quote")
            .GetProperty("05. price")
            .GetString();
if (string.IsNullOrEmpty(priceStr))
{
    throw new Exception($"Price not found for symbol {symbol}");
}
        return decimal.Parse(priceStr);
    }
    }
}