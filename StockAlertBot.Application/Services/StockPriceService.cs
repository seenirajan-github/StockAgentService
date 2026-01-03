using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Json;

namespace StockAlertBot.Application.Services
{
    public class StockPriceService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public StockPriceService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<decimal> GetPriceAsync(string symbol)
        {
            var apiKey = _configuration["StockApi:ApiKey"];
            var url = $"https://api.twelvedata.com/price?symbol={symbol}&apikey={apiKey}";

            var response = await _httpClient.GetFromJsonAsync<StockPriceResponse>(url);
            return decimal.Parse(response!.Price);
        }
         private class StockPriceResponse
        {
            public string Price { get; set; } = string.Empty;
        }
    }
}