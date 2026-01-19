using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using SmartMealClient.Models;
using SmartMealClient.Tests.Integration;
using Xunit;

namespace SmartMealClient.Tests;

public class SmartMealMinimalApiIntegrationTests
    : IClassFixture<SmartMealApiFactory>
{
    private readonly HttpClient _client;

    public SmartMealMinimalApiIntegrationTests(SmartMealApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Get_Menu_Returns_Ok_And_Data()
    {
        // Act
        var response = await _client.GetAsync("/menu");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var menu = await response.Content.ReadFromJsonAsync<List<MenuItem>>();

        Assert.NotNull(menu);
        Assert.Single(menu!);
        Assert.Equal("5979224", menu![0].Id);
    }

    [Fact]
    public async Task Post_Order_Returns_Accepted()
    {
        var order = new Order
        {
            OrderId = Guid.NewGuid(),
            MenuItems =
            {
                new OrderItem
                {
                    Id = "5979224",
                    Quantity = "1"
                }
            }
        };

        var response = await _client.PostAsJsonAsync("/orders", order);

        Assert.Equal(HttpStatusCode.Accepted, response.StatusCode);
    }
}
