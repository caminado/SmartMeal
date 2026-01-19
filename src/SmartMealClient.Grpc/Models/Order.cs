namespace SmartMealClient.Models
{
    public class Order
    {
        public string Id { get; set; } = string.Empty;
        public List<OrderItem> OrderItems { get; set; } = new();
    }

    public class OrderItem
    {
        public string Id { get; set; } = string.Empty;
        public double Quantity { get; set; }
    }
}