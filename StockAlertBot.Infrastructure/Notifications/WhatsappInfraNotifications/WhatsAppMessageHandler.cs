using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StockAlertBot.Application.Interfaces.WhatsAppInterfaces;
using StockAlertBot.Application.WhatsappAlertsParsing;
using StockAlertBot.Domain.Entities;
using StockAlertBot.Domain.Enums;
using StockAlertBot.Infrastructure.Data;

namespace StockAlertBot.Infrastructure.Notifications.WhatsappInfraNotifications
{
    public class WhatsAppMessageHandler : IWhatsAppMessageHandler
    {
        private readonly StockAlertDbContext _db;
        private readonly IWhatsAppSender _sender;
        private readonly ILogger<WhatsAppMessageHandler> _logger;
        private readonly IAlertTextParser _parser;
        private readonly IAlertLimitService _limitService;
        public WhatsAppMessageHandler(
            StockAlertDbContext db,
            IWhatsAppSender sender,
            IAlertTextParser parser,
    IAlertLimitService limitService,
            ILogger<WhatsAppMessageHandler> logger)
        {
            _db = db;
            _sender = sender;
            _parser = parser;
            _limitService = limitService;
            _logger = logger;
        }

        public async Task HandleAsync(JsonElement payload)
        {
            if (!payload.TryGetProperty("entry", out JsonElement entryArray))
            {
                _logger.LogInformation("ℹ️ Webhook received without entry");
                return;
            }
            var change = entryArray[0]
                .GetProperty("changes")[0]
                .GetProperty("value");
            if (!change.TryGetProperty("messages", out JsonElement messages))
            {
                _logger.LogInformation("ℹ️ Webhook event without messages");
                return;
            }
            var message = messages[0];
            var phone = message.GetProperty("from").GetString();
            var text = message.GetProperty("text").GetProperty("body").GetString();
if (string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(text))
            {
                _logger.LogWarning("⚠️ Invalid WhatsApp message payload");
                return;
            }
            _logger.LogInformation(
                "📩 WhatsApp message received from {Phone}: {Text}",
                phone, text);
            var user = await _db.WhatsAppUsers
                .FirstOrDefaultAsync(x => x.PhoneNumber == phone);

            if (user == null)
            {
                user = new WhatsAppUser
                {
                    PhoneNumber = phone
                };

                _db.WhatsAppUsers.Add(user);
                await _db.SaveChangesAsync();

                await SendWelcomeMessage(phone);
                return;
            }

            user.LastSeenAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            await HandleMenu(phone, text);
        }

        private async Task SendWelcomeMessage(string phone)
        {
            var msg =
@"👋 Welcome to AI Stock Alert Bot!

Choose an option:
1️⃣ Set Stock Alert (2 alerts free / day)
   Format: RELIANCE > 400

2️⃣ Cancel ongoing alerts
3️⃣ Show created alerts
4️⃣ Subscribe (Unlimited alerts)

Reply with option number.";

            await _sender.SendTextAsync(phone, msg);
        }

        private async Task HandleMenu(string phone, string? text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return;
            var parsed = _parser.Parse(text);

            if (parsed != null)
            {
                await HandleAlertCreation(phone, parsed);
                return;
            }
            switch (text.Trim())
            {
                case "1":
                    await _sender.SendTextAsync(
                        phone,
                        "📈 Send alert in format:\nRELIANCE > 400");
                    break;

                case "2":
                    await _sender.SendTextAsync(
                        phone,
                        "🗑 Cancel feature coming next.");
                    break;

                case "3":
                    await _sender.SendTextAsync(
                        phone,
                        "📄 Listing alerts coming next.");
                    break;

                case "4":
                    await _sender.SendTextAsync(
                        phone,
                        "💳 Subscription coming soon.");
                    break;

                default:
                    await _sender.SendTextAsync(
                        phone,
                        "❌ Invalid option. Reply 1–4.");
                    break;
            }
        }
        private async Task HandleAlertCreation(
    string phone,
    ParsedAlertRequest parsed)
        {
            var canCreate = await _limitService.CanCreateAlertAsync(phone);

            if (!canCreate)
            {
                await _sender.SendTextAsync(
                    phone,
                    "❌ Free limit reached (2 alerts/day).\nSubscribe for unlimited alerts.");
                return;
            }

            var alert = new StockAlert
            {
                StockSymbol = parsed.StockSymbol,
                Condition = parsed.Condition,
                TargetPrice = parsed.TargetPrice,
                PhoneNumber = phone,
                IsActive = true,
                Market = Market.NSE
            };

            _db.StockAlerts.Add(alert);
            await _db.SaveChangesAsync();

            await _sender.SendTextAsync(
                phone,
                $"✅ Alert created:\n{parsed.StockSymbol} {parsed.Condition} {parsed.TargetPrice}");
        }

    }
}