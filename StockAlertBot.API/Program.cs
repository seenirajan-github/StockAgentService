using Microsoft.EntityFrameworkCore;
using StockAlertBot.Infrastructure.Data;
using StockAlertBot.Infrastructure.BackgroundJobs;
using StockAlertBot.Application.Services;
using StockAlertBot.Application.Interfaces;
using StockAlertBot.Infrastructure.Repositories;
using StockAlertBot.Infrastructure.InfraServices;
using StockAlertBot.Infrastructure.Notifications;
using StockAlertBot.Infrastructure.Zerodha;
using StockAlertBot.Infrastructure.Zerodha.Instrument;

var builder = WebApplication.CreateBuilder(args);

//var connectionString = "Data Source=stockalerts.db";
var connectionString = builder.Configuration.GetValue<string>("ConnectionStrings:Default");

builder.Services.AddDbContext<StockAlertDbContext>(options =>
{
    options.UseSqlite(connectionString);
});
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHostedService<PriceCheckService>();
builder.Services.AddScoped<IStockAlertRepository, StockAlertRepository>();
builder.Services.AddScoped<IStockAlertService, StockAlertService>();
builder.Services.AddScoped<IStockAlertProcessor, StockAlertProcessor>();
builder.Services.AddHostedService<StockAlertBackgroundService>();
builder.Services.AddScoped<INotificationService, ConsoleNotificationService>();
builder.Services.AddHttpClient();
builder.Services.AddScoped<IStockPriceService, ZerodhaStockPriceService>();
builder.Services.AddScoped<IZerodhaAuthService, ZerodhaAuthService>();
builder.Services.AddScoped<ZerodhaInstrumentService>();
builder.Services.AddHostedService<ZerodhaInstrumentRefreshJob>();

// if (builder.Configuration.GetValue<bool>("StockApi:UseMock"))
// {
//     builder.Services.AddScoped<IStockPriceService, MockStockPriceService>();
// }
// else
// {
//     //builder.Services.AddHttpClient<IStockPriceService, RealStockPriceService>();
//     builder.Services.AddScoped<IStockPriceService, ZerodhaStockPriceService>();

// }

var app = builder.Build();

//Enable WAL once on startup
using (var scope = app.Services.CreateScope())
{
    var logger = scope.ServiceProvider
        .GetRequiredService<ILoggerFactory>()
        .CreateLogger("SQLite");

    SqliteInitializer.EnableWal(connectionString, logger);
}
app.UseRouting();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();
app.Run();
