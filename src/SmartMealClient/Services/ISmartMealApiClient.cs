using SmartMealClient.Models;

namespace SmartMealClient.Services;

public interface ISmartMealApiClient
{
    Task<IReadOnlyList<MenuItem>> GetMenuAsync(bool withPrice = true);
    Task SendOrderAsync(Order order);
}
