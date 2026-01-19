using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SmartMealClient.Models;
using SmartMealClient.Options;
using SmartMealClient.Services;
using Xunit;

namespace SmartMealClient.Tests;

public class SmartMealApiClientTests
{
    private static SmartMealOptions CreateValidOptions() => new()
    {
        BaseUrl = "https://example.com/api",
        Username = "user",
        Password = "pass"
    };

    private static ISmartMealApiClient CreateClient(string responseJson)
    {
        var handler = new StubHttpMessageHandler(responseJson);
        var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("https://example.com/api")
        };

        var options = Microsoft.Extensions.Options.Options.Create(CreateValidOptions());

        return new SmartMealApiClient(httpClient, options);
    }

    [Fact]
    public async Task GetMenuAsync_Returns_MenuItems_When_Success()
    {
        // Arrange
        var json = """
        {
          "Command": "GetMenu",
          "Success": true,
          "ErrorMessage": "",
          "Data": {
            "MenuItems": [
              {
                "Id": "5979224",
                "Article": "A1004292",
                "Name": "Каша гречневая",
                "Price": 50,
                "IsWeighted": false,
                "FullPath": "ПРОИЗВОДСТВО\\\\Гарниры",
                "Barcodes": [ "57890975627974236429" ]
              }
            ]
          }
        }
        """;

        var client = CreateClient(json);

        // Act
        var menu = await client.GetMenuAsync();

        // Assert
        Assert.Single(menu);
        Assert.Equal("5979224", menu[0].Id);
        Assert.Equal("Каша гречневая", menu[0].Name);
    }

    [Fact]
    public async Task GetMenuAsync_Throws_When_Success_False()
    {
        // Arrange
        var json = """
        {
          "Command": "GetMenu",
          "Success": false,
          "ErrorMessage": "Some error",
          "Data": null
        }
        """;

        var client = CreateClient(json);

        // Act & Assert
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(
            () => client.GetMenuAsync());

        Assert.Contains("Some error", ex.Message);
    }

    [Fact]
    public async Task SendOrderAsync_Does_Not_Throw_When_Success()
    {
        // Arrange
        var json = """
        {
          "Command": "SendOrder",
          "Success": true,
          "ErrorMessage": ""
        }
        """;

        var client = CreateClient(json);

        var order = new Order
        {
            OrderId = Guid.NewGuid()
        };
        order.MenuItems.Add(new OrderItem
        {
            Id = "5979224",
            Quantity = "1"
        });

        // Act & Assert
        await client.SendOrderAsync(order);
    }

    [Fact]
    public async Task SendOrderAsync_Throws_When_Success_False()
    {
        // Arrange
        var json = """
        {
          "Command": "SendOrder",
          "Success": false,
          "ErrorMessage": "Order error"
        }
        """;

        var client = CreateClient(json);

        var order = new Order
        {
            OrderId = Guid.NewGuid()
        };

        // Act & Assert
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(
            () => client.SendOrderAsync(order));

        Assert.Contains("Order error", ex.Message);
    }

    private class StubHttpMessageHandler : HttpMessageHandler
    {
        private readonly string _responseJson;

        public StubHttpMessageHandler(string responseJson)
        {
            _responseJson = responseJson;
        }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(_responseJson)
            };

            return Task.FromResult(response);
        }
    }
}
