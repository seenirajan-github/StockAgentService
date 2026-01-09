using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StockAlertBot.Application.Interfaces
{
    public interface IZerodhaAuthService
    {
        Task<string> GenerateLoginUrlAsync();
    Task HandleCallbackAsync(string requestToken);
    Task<string> GetValidAccessTokenAsync();
    }
}