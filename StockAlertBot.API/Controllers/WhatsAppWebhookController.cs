using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using StockAlertBot.Application.Interfaces.WhatsAppInterfaces;

namespace StockAlertBot.API.Controllers
{
    [ApiController]
    [Route("api/webhook/whatsapp")]
    public class WhatsAppWebhookController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly IWhatsAppMessageHandler _handler;

        public WhatsAppWebhookController(
            IConfiguration config,
            IWhatsAppMessageHandler handler)
        {
            _config = config;
            _handler = handler;
        }

        // Meta verification
        [HttpGet]
        public IActionResult Verify(
            [FromQuery(Name = "hub.mode")] string mode,
            [FromQuery(Name = "hub.verify_token")] string token,
            [FromQuery(Name = "hub.challenge")] string challenge)
        {
            if (mode == "subscribe" &&
                token == _config["WhatsApp:VerifyToken"])
            {
                return Ok(challenge);
            }

            return Unauthorized();
        }

        // Incoming messages
        [HttpPost]
        public async Task<IActionResult> Receive([FromBody] JsonElement payload)
        {
            await _handler.HandleAsync(payload);
            return Ok();
        }
    }
}