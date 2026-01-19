using Newtonsoft.Json;

namespace SmartMealClient.Models;

public class Order
{
    [JsonProperty("OrderId")]
    public Guid OrderId { get; set; }

    [JsonProperty("MenuItems")]
    public List<OrderItem> MenuItems { get; set; } = new();
}
