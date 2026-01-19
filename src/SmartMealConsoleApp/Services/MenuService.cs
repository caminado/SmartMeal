using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SmartMealClient.Models;
using SmartMealClient.Services;

namespace SmartMealConsoleApp.Services;

public class MenuService
{
    private readonly ISmartMealApiClient _client;
    private readonly ILogger<MenuService> _logger;
    private readonly IConfiguration _configuration;
    private readonly DatabaseService _dbService;

    public MenuService(
        ISmartMealApiClient client,
        ILogger<MenuService> logger,
        IConfiguration configuration,
        DatabaseService dbService)
    {
        _client = client;
        _logger = logger;
        _configuration = configuration;
        _dbService = dbService;
    }

    public async Task InitializeDatabaseAsync()
    {
        await _dbService.EnsureDatabaseAsync();
    }

    public async Task<List<OrderItem>> InputOrderAsync(List<MenuItem> menuItems)
    {
        var availableIds = menuItems.Select(m => m.Id).ToHashSet(StringComparer.OrdinalIgnoreCase);

        while (true)
        {
            Console.WriteLine( "Введите заказ (Код1:Количество1;Код2:Количество2):");

            var input = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(input)) continue;

            var orderItems = ParseOrderInput(input, availableIds);
            if (orderItems != null)
            {
                return orderItems;
            }
        }
    }

    public async Task SendOrderAsync(List<OrderItem> orderItems)
    {
        var order = new Order
        {
            OrderId = Guid.NewGuid(),
            MenuItems = orderItems
        };

        try
        {
            await _client.SendOrderAsync(order);
            _logger.LogInformation("УСПЕХ");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка отправки заказа: {Message}", ex.Message);
            throw;
        }
    }

    public async Task<List<MenuItem>> GetAndSaveMenuAsync()
    {
        var menuItems = await _client.GetMenuAsync();

        await _dbService.SaveMenuAsync(menuItems);

        foreach (var item in menuItems)
        {
            _logger.LogInformation(
                "{Name} – {Id} ({Article}) – {Price:C}",
                item.Name, item.Id, item.Article, item.Price);
        }

        return menuItems.ToList();
    }

    private static List<OrderItem>? ParseOrderInput(
        string input, HashSet<string> availableIds)
    {
        var items = new List<OrderItem>();

        foreach (var pair in input.Split(';', StringSplitOptions.RemoveEmptyEntries))
        {
            var parts = pair.Split(':');
            if (parts.Length != 2) return null;

            var id = parts[0].Trim();
            var quantityStr = parts[1].Trim();

            if (!decimal.TryParse(quantityStr, out var quantity) || quantity <= 0)
            {
                Console.WriteLine($"Некорректное количество: {quantityStr}");
                return null;
            }

            if (!availableIds.Contains(id))
            {
                Console.WriteLine($"Код не найден: {id}");
                return null;
            }

            items.Add(new OrderItem
            {
                Id = id,
                Quantity = quantity.ToString("F3", System.Globalization.CultureInfo.InvariantCulture)
            });
        }

        return items.Any() ? items : null;
    }
}
