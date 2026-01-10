using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using StockAlertBot.Domain.Entities;

namespace StockAlertBot.Application.Interfaces
{
    public interface IZerodhaAuthService
    {
        Task<string> GenerateLoginUrlAsync();
    Task HandleCallbackAsync(string requestToken);
    Task<string> GetValidAccessTokenAsync();
    Task<ZerodhaSession> GetValidSessionAsync();
    }
}