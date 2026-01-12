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
using Serilog;
using StockAlertBot.Infrastructure.Zerodha.WebSocket;
using StockAlertBot.Infrastructure.Services;
using StockAlertBot.Application.Interfaces.WhatsAppInterfaces;
using StockAlertBot.Infrastructure.Notifications.WhatsappInfraNotifications;
using StockAlertBot.Infrastructure.Notifications.WhatsappAlertsParser;
var builder = WebApplication.CreateBuilder(args);

//var connectionString = "Data Source=stockalerts.db";
var connectionString = builder.Configuration.GetValue<string>("ConnectionStrings:Default");
builder.Logging.ClearProviders();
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
builder.Services.AddHttpClient();
builder.Services.AddScoped<IStockPriceService, ZerodhaStockPriceService>();
builder.Services.AddScoped<IZerodhaAuthService, ZerodhaAuthService>();
builder.Services.AddScoped<ZerodhaInstrumentService>();
builder.Services.AddSingleton<ZerodhaWebSocketClient>();
builder.Services.AddHostedService<ZerodhaWebSocketHostedService>();
builder.Services.AddScoped<IAlertEvaluator, AlertEvaluator>();
builder.Services.AddScoped<ZerodhaTickDispatcher>();
builder.Services.AddSingleton<ZerodhaInstrumentCache>();
builder.Services.AddSingleton<ZerodhaTickThrottle>();
builder.Services.AddSingleton<IMarketResolver, MarketResolver>();
builder.Services.AddSingleton<ZerodhaWebSocketHealth>();
builder.Services.AddSingleton<IWebSocketHealth>(
    sp => sp.GetRequiredService<ZerodhaWebSocketHealth>());
builder.Services.AddSingleton<IWebSocketHealthWriter>(
    sp => sp.GetRequiredService<ZerodhaWebSocketHealth>());
builder.Services.AddScoped<INotificationQueue, NotificationQueue>();
builder.Services.AddScoped<IWhatsAppMessageHandler, WhatsAppMessageHandler>();
builder.Services.AddScoped<IWhatsAppSender, WhatsAppSender>();
builder.Services.AddScoped<IAlertTextParser, AlertTextParser>();
builder.Services.AddScoped<IAlertLimitService, AlertLimitService>();
builder.Services.AddScoped<INotificationChannel, ConsoleNotificationService>();
builder.Services.AddScoped<INotificationChannel, WhatsAppNotificationChannel>();

builder.Services.AddHttpClient();


//builder.Services.AddHostedService<ZerodhaInstrumentRefreshJob>(); // Uncomment when production for testing already data is available

// if (builder.Configuration.GetValue<bool>("StockApi:UseMock"))
// {
//     builder.Services.AddScoped<IStockPriceService, MockStockPriceService>();
// }
// else
// {
//     //builder.Services.AddHttpClient<IStockPriceService, RealStockPriceService>();
//     builder.Services.AddScoped<IStockPriceService, ZerodhaStockPriceService>();

// }

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .WriteTo.File(
        path: "Logs/stock-alert-.log",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 5,        // ✅ last 5 days
        fileSizeLimitBytes: 10_000_000,    // ✅ 10 MB
        rollOnFileSizeLimit: true,
        shared: true
    )
    .CreateLogger();

builder.Host.UseSerilog();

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
