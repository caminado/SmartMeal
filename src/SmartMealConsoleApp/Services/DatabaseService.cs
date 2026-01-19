using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SmartMealClient.Models;
using SmartMealConsoleApp.Data;
using SmartMealConsoleApp.Models;

namespace SmartMealConsoleApp.Services;

public class DatabaseService
{
    private readonly ILogger<DatabaseService> _logger;
    private readonly IServiceProvider _serviceProvider;

    public DatabaseService(
        ILogger<DatabaseService> logger,
        IServiceProvider serviceProvider)
    {
        _logger = logger;
        _serviceProvider = serviceProvider;
    }

    public async Task EnsureDatabaseAsync()
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<SmartMealDbContext>();

        try
        {
            await context.Database.MigrateAsync();
            _logger.LogInformation("База данных и таблица MenuItems созданы/проверены");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка инициализации БД");
            throw;
        }
    }

    public async Task SaveMenuAsync(IReadOnlyList<MenuItem> menuItems)
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<SmartMealDbContext>();

        var entities = menuItems
            .Select(m => new MenuItemEntity
            {
                Id = m.Id,
                Article = m.Article,
                Name = m.Name,
                Price = m.Price,
                IsWeighted = m.IsWeighted,
                FullPath = m.FullPath,
                Barcodes = m.Barcodes.ToArray()
            });

        // add new and skip existing
        context.MenuItems.AddRange(
            entities
            .Where(e => 
                !context.MenuItems.Any(existing => existing.Id == e.Id)
                )
            );

        await context.SaveChangesAsync();
        _logger.LogInformation("Сохранено {Count} новых блюд в БД", entities.Count());
    }
}
