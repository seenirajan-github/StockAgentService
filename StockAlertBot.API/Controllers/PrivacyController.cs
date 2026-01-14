using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace StockAlertBot.API.Controllers
{
    [ApiController]
    [Route("docs/privacy")]
    public class PrivacyController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            var html = @"
<!DOCTYPE html>
<html>
<head>
    <title>Privacy Policy</title>
    <meta charset='utf-8' />
</head>
<body>
    <h1>Privacy Policy</h1>

    <p>This application is a WhatsApp-based AI Stock Alert Bot.</p>

    <h2>Information We Collect</h2>
    <ul>
        <li>WhatsApp phone number</li>
        <li>Messages sent to the bot (stock alert commands)</li>
    </ul>

    <h2>How We Use Information</h2>
    <ul>
        <li>Create and manage stock alerts</li>
        <li>Send alert notifications back to the same WhatsApp number</li>
    </ul>

    <h2>Data Storage</h2>
    <p>Data is stored securely and is not shared with third parties.</p>

    <h2>Contact</h2>
    <p>If you have questions, contact the developer.</p>

    <p><em>Last updated: January 2026</em></p>
</body>
</html>";

            return Content(html, "text/html");
        }
    }
}