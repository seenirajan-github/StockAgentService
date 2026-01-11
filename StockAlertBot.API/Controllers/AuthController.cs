using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using StockAlertBot.Application.Interfaces;

namespace StockAlertBot.API.Controllers
{
    [ApiController]
    [Route("auth/zerodha")]
    public class AuthController : ControllerBase
    {
        private readonly IZerodhaAuthService _authService;

    public AuthController(IZerodhaAuthService authService)
    {
        _authService = authService;
    }

    [HttpGet("login")]
    public async Task<IActionResult> Login()
    {
        var url = await _authService.GenerateLoginUrlAsync();
        return Redirect(url);
    }

    [HttpGet("callback")]
    public async Task<IActionResult> Callback([FromQuery] string request_token)
    {
        Console.WriteLine("Requesting zerodha token...");
        await _authService.HandleCallbackAsync(request_token);
        Console.WriteLine("Token received.");
        return Ok("Zerodha authentication successful");
    }
    [HttpGet("test-token")]
public async Task<IActionResult> TestToken()
{
    var token = await _authService.GetValidAccessTokenAsync();
    return Ok(token[..10] + "...");
}
    }
}