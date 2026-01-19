using Google.Protobuf.WellKnownTypes;
using Grpc.Net.Client;
using Sms.Test;

namespace SmartMealClient.Services;

public class SmartMealGrpcClient : ISmartMealApiClient, IDisposable
{
    private readonly SmsTestService.SmsTestServiceClient _client;
    private readonly GrpcChannel _channel;

    public SmartMealGrpcClient(string grpcEndpoint)
    {
        _channel = GrpcChannel.ForAddress(grpcEndpoint);
        _client = new SmsTestService.SmsTestServiceClient(_channel);
    }

    public async Task<List<MenuItem>> GetMenuAsync(bool withPrice = true)
    {
        var request = new BoolValue { Value = withPrice };

        var response = await _client.GetMenuAsync(request);

        if (!response.Success)
        {
            throw new InvalidOperationException($"gRPC error: {response.ErrorMessage}");
        }

        return response.MenuItems.Select(item => new MenuItem
            {
                Id = item.Id,
                Article = item.Article,
                Name = item.Name,
                Price = item.Price,
                IsWeighted = item.IsWeighted,
                FullPath = item.FullPath,
                Barcodes = { item.Barcodes }
            })
            .ToList();
    }

    public async Task SendOrderAsync(Order order)
    {
        var grpcOrder = new Order
        {
            Id = order.Id,
            OrderItems = { order.OrderItems.Select(oi => new OrderItem
            {
                Id = oi.Id,
                Quantity = (double)oi.Quantity
            }) }
        };

        var response = await _client.SendOrderAsync(grpcOrder);

        if (!response.Success)
        {
            throw new InvalidOperationException($"gRPC error: {response.ErrorMessage}");
        }
    }

    public void Dispose()
    {
        _channel.Dispose();
    }
}
