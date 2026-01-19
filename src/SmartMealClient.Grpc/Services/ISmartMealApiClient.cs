using Sms.Test;

namespace SmartMealClient.Services;

public interface ISmartMealApiClient
{
    Task<List<MenuItem>> GetMenuAsync(bool withPrice = true);
    Task SendOrderAsync(Order order);
}
