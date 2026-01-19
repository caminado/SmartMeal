using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Serilog;
using SmartMealClient.Options;
using SmartMealClient.Services;
using SmartMealConsoleApp.Data;
using SmartMealConsoleApp.Services;


Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .WriteTo.File(
        path: $"logs/test-sms-console-app-{DateTime.Now:yyyyMMdd}.log",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 7)
    .CreateLogger();

var builder = Host.CreateApplicationBuilder(args);

builder.Configuration
    .AddJsonFile("appsettings.json", optional: false)
    .AddJsonFile("appsettings.Development.json", optional: true)
    .AddEnvironmentVariables();

builder.Services.Configure<SmartMealOptions>(
    builder.Configuration.GetSection(SmartMealOptions.SectionName));


builder.Services.AddHttpClient<ISmartMealApiClient, SmartMealApiClient>();
builder.Services.AddScoped<DatabaseService>();
builder.Services.AddScoped<MenuService>();

var connString = builder.Configuration.GetConnectionString("PostgreSQL")
    ?? builder.Configuration["PostgreSQL:ConnectionString"]
    ?? throw new InvalidOperationException("PostgreSQL connection string not found");

builder.Services.AddDbContextPool<SmartMealDbContext>(options =>
{
    options.EnableDetailedErrors();
    options.UseNpgsql(connString, npgsqlOptions =>
    {
        var dllWithMigrations = typeof(SmartMealDbContext).Assembly.FullName!;
        npgsqlOptions.MigrationsAssembly(dllWithMigrations);
    });
    options.EnableSensitiveDataLogging(false);
    options.LogTo(Console.WriteLine, LogLevel.None);
});

var host = builder.Build();

using var logging = host.Services.GetRequiredService<ILoggerFactory>();
Log.Logger = Log.Logger.ForContext<Program>();

var logger = host.Services.GetRequiredService<ILogger<Program>>();
var menuService = host.Services.GetRequiredService<MenuService>();


try
{
    logger.LogInformation("=== Smart Meal Console App ===");
    
    // 1. Инициализация БД
    await menuService.InitializeDatabaseAsync();
    logger.LogInformation("База данных инициализирована");

    // 2-3. Получить меню, сохранить в БД, вывести
    var menuItems = await menuService.GetAndSaveMenuAsync();
    logger.LogInformation("Меню получено и сохранено");

    // 4-6. Ввод заказа с валидацией
    var orderItems = await menuService.InputOrderAsync(menuItems);
    logger.LogInformation("Заказ введен и валидирован");

    // 7-8. Отправить заказ
    await menuService.SendOrderAsync(orderItems);
    logger.LogInformation("Заказ отправлен. УСПЕХ!");
}
catch (Exception ex)
{
    logger.LogError(ex, "Ошибка выполнения: {Message}", ex.Message);
}
finally
{
    await host.StopAsync();
}
