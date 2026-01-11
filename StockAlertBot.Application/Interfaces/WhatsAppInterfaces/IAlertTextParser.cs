using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using StockAlertBot.Application.WhatsappAlertsParsing;

namespace StockAlertBot.Application.Interfaces.WhatsAppInterfaces
{
    public interface IAlertTextParser
    {
        ParsedAlertRequest? Parse(string message);
    }
}