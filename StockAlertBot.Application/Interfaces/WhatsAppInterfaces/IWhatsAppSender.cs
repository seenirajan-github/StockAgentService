using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StockAlertBot.Application.Interfaces.WhatsAppInterfaces
{
    public interface IWhatsAppSender
    {
        Task SendTextAsync(string phoneNumber, string message);
    }
}