using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using StockAlertBot.Application.DTOs;
using StockAlertBot.Application.Services;

namespace StockAlertBot.API.Controllers
{
    [ApiController]
    [Route("api/alerts")]
    public class AlertsController : ControllerBase
    {
         private readonly IStockAlertService _service;

    public AlertsController(IStockAlertService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateAlertRequest request)
    {
        var id = await _service.CreateAsync(request);
        return Ok(new { AlertId = id });
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _service.GetAllAsync());
    }
    }
}