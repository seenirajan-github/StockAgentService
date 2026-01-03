using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.Extensions.Configuration;

namespace StockAlertBot.Application.Services
{
    public class WhatsAppService
    {
         private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public WhatsAppService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task SendMessageAsync(string to, string message)
        {
            var phoneId = _configuration["WhatsApp:PhoneNumberId"];
            var token = _configuration["WhatsApp:Token"];

            var request = new HttpRequestMessage(
                HttpMethod.Post,
                $"https://graph.facebook.com/v19.0/{phoneId}/messages");

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            request.Content = JsonContent.Create(new
            {
                messaging_product = "whatsapp",
                to,
                type = "text",
                text = new { body = message }
            });

            await _httpClient.SendAsync(request);
        }
    }
}