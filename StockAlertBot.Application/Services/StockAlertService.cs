
using StockAlertBot.Domain.Entities;
using StockAlertBot.Application.DTOs;
using StockAlertBot.Application.Interfaces;
using StockAlertBot.Domain.Enums;

namespace StockAlertBot.Application.Services
{
    public class StockAlertService : IStockAlertService
    {
   private readonly IStockAlertRepository _repository;
private readonly IMarketResolver _marketResolver;
    public StockAlertService(IStockAlertRepository repository,IMarketResolver marketResolver)
    {
        _repository = repository;
        _marketResolver=marketResolver;
    }

    public async Task<int> CreateAsync(CreateAlertRequest request)
    {
        Market market;

if (request.Market.HasValue)
{
    market = request.Market.Value;
}
else
{
    market = _marketResolver.Resolve(request.StockSymbol);
}
        var alert = new StockAlert
        {
            StockSymbol = request.StockSymbol,
            TargetPrice = request.TargetPrice,
            Condition = request.Condition,
            PhoneNumber = request.PhoneNumber,
            IsActive = true
        };

        await _repository.AddAsync(alert);
        return alert.Id;
    }

    public async Task<List<AlertResponse>> GetAllAsync()
    {
        var alerts = await _repository.GetAllAsync();

        return alerts.Select(a => new AlertResponse
        {
            Id = a.Id,
            StockSymbol = a.StockSymbol,
            TargetPrice = a.TargetPrice,
            Condition = a.Condition,
            IsActive = a.IsActive,
            IsTriggered = a.IsTriggered,
            CreatedAt = a.CreatedAt
        }).ToList();
    }
    }
}