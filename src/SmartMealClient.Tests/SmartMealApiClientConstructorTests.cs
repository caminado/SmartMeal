using Microsoft.Extensions.Options;
using SmartMealClient.Options;
using SmartMealClient.Services;
using System;
using System.Net.Http;
using Xunit;

namespace SmartMealClient.Tests;

public class SmartMealApiClientConstructorTests
{
    private static HttpClient CreateHttpClient()
    {
        return new HttpClient
        {
            BaseAddress = new Uri("https://example.com/api")
        };
    }

    [Fact]
    public void Ctor_Throws_When_Options_Null()
    {
        var httpClient = CreateHttpClient();
        IOptions<SmartMealOptions>? options = null;

        Assert.Throws<ArgumentNullException>(
            () => new SmartMealApiClient(httpClient, options!));
    }

    [Fact]
    public void Ctor_Throws_When_BaseUrl_Empty()
    {
        var httpClient = CreateHttpClient();
        var opts = new SmartMealOptions
        {
            BaseUrl = "",
            Username = "user",
            Password = "pass"
        };
        var options = Microsoft.Extensions.Options.Options.Create(opts);

        var ex = Assert.Throws<InvalidOperationException>(
            () => new SmartMealApiClient(httpClient, options));

        Assert.Contains("BaseUrl", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Ctor_Throws_When_BaseUrl_Null()
    {
        var httpClient = new HttpClient();
        var opts = new SmartMealOptions
        {
            BaseUrl = null!,
            Username = "user",
            Password = "pass"
        };
        var options = Microsoft.Extensions.Options.Options.Create(opts);

        var ex = Assert.Throws<InvalidOperationException>(
            () => new SmartMealApiClient(httpClient, options));

        Assert.Contains("BaseUrl", ex.Message, StringComparison.OrdinalIgnoreCase);
    }
}
