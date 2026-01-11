using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using StockAlertBot.Application.Interfaces;
using StockAlertBot.Domain.Entities;
using StockAlertBot.Infrastructure.Data;

namespace StockAlertBot.Infrastructure.Zerodha
{
    public class ZerodhaAuthService : IZerodhaAuthService
    {
        private readonly StockAlertDbContext _db;
    private readonly IConfiguration _config;

    public ZerodhaAuthService(StockAlertDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    public Task<string> GenerateLoginUrlAsync()
    {
        var apiKey = _config["Zerodha:ApiKey"];
        var redirectUrl = _config["Zerodha:RedirectUrl"];

        return Task.FromResult(
            $"https://kite.zerodha.com/connect/login?v=3&api_key={apiKey}&redirect_uri={redirectUrl}"
        );
    }

    public async Task HandleCallbackAsync(string requestToken)
    {
        var apiKey = _config["Zerodha:ApiKey"];
        var apiSecret = _config["Zerodha:ApiSecret"];

        using var http = new HttpClient();

        var response = await http.PostAsync(
            "https://api.kite.trade/session/token",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["api_key"] = apiKey,
                ["request_token"] = requestToken,
                ["checksum"] = GenerateChecksum(apiKey, requestToken, apiSecret)
            })
        );

        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        var accessToken = JsonDocument.Parse(json)
            .RootElement.GetProperty("data")
            .GetProperty("access_token")
            .GetString()!;

        _db.ZerodhaSessions.RemoveRange(_db.ZerodhaSessions);
        _db.ZerodhaSessions.Add(new ZerodhaSession
        {
            AccessToken = accessToken,
            ExpiresAt = DateTime.UtcNow.Date.AddDays(1)
        });

        await _db.SaveChangesAsync();
        Console.WriteLine($"Zerodha access token generated at {DateTime.UtcNow}");
    }

    public async Task<string> GetValidAccessTokenAsync()
    {
        var session = await _db.ZerodhaSessions.OrderByDescending(x => x.CreatedAt)
    .FirstOrDefaultAsync();

        if (session == null || session.ExpiresAt < DateTime.UtcNow)
            throw new Exception("Zerodha access token expired. Re-login required.");

        return session.AccessToken;
    }

    private static string GenerateChecksum(string apiKey, string requestToken, string apiSecret)
    {
        using var sha = SHA256.Create();
        var input = $"{apiKey}{requestToken}{apiSecret}";
        return Convert.ToHexString(sha.ComputeHash(Encoding.UTF8.GetBytes(input))).ToLower();
    }
    public async Task<ZerodhaSession> GetValidSessionAsync()
{
    var session = await _db.ZerodhaSessions
        .OrderByDescending(x => x.CreatedAt)
        .FirstOrDefaultAsync();

    if (session == null)
        throw new InvalidOperationException("No Zerodha session found");

    if (session.ExpiresAt <= DateTime.UtcNow)
        throw new InvalidOperationException("Zerodha session expired");

    return session;
}

    }
}