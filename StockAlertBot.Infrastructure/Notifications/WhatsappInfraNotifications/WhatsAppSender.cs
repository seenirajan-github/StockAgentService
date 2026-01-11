using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using StockAlertBot.Application.Interfaces.WhatsAppInterfaces;

namespace StockAlertBot.Infrastructure.Notifications.WhatsappInfraNotifications
{
    public class WhatsAppSender : IWhatsAppSender
    {
        private readonly HttpClient _http;
        private readonly IConfiguration _config;

        public WhatsAppSender(HttpClient http, IConfiguration config)
        {
            _http = http;
            _config = config;
        }

        public async Task SendTextAsync(string phoneNumber, string message)
        {
            var payload = new
            {
                messaging_product = "whatsapp",
                to = phoneNumber,
                type = "text",
                text = new { body = message }
            };

            var request = new HttpRequestMessage(
                HttpMethod.Post,
                $"https://graph.facebook.com/v18.0/{_config["WhatsApp:PhoneNumberId"]}/messages");

            request.Headers.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer",
                    _config["WhatsApp:AccessToken"]);

            request.Content = new StringContent(
                JsonSerializer.Serialize(payload),
                Encoding.UTF8,
                "application/json");

            await _http.SendAsync(request);
        }
    }
}