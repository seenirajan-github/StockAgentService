using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace StockAlertBot.Application.Interfaces.WhatsAppInterfaces
{
    public interface IWhatsAppMessageHandler
    {
        Task HandleAsync(JsonElement payload);
    }
}