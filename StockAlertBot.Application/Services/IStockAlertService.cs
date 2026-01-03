using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using StockAlertBot.Application.DTOs;

namespace StockAlertBot.Application.Services
{
    public interface IStockAlertService
    {
          Task<int> CreateAsync(CreateAlertRequest request);
    Task<List<AlertResponse>> GetAllAsync();
    }
}