using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using SmartMealClient.Options;
using SmartMealClient.Services;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SmartMealClient.Tests.Integration;

public class SmartMealApiFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Подменяем реальные опции на тестовые
            services.RemoveAll<IOptions<SmartMealOptions>>();
            services.AddOptions<SmartMealOptions>()
                .Configure(options =>
                {
                    options.BaseUrl = "https://fake-remote.example/api";
                    options.Username = "test";
                    options.Password = "test";
                });

            // Подменяем ISmartMealApiClient на фейковый (чтобы не ходить наружу)
            services.RemoveAll<ISmartMealApiClient>();
            services.AddSingleton<ISmartMealApiClient, FakeSmartMealApiClient>();
        });
    }

    // Фейковая реализация клиента для интеграционных тестов
    private class FakeSmartMealApiClient : ISmartMealApiClient
    {
        public Task<IReadOnlyList<SmartMealClient.Models.MenuItem>> GetMenuAsync(bool withPrice = true)
        {
            var items = new List<SmartMealClient.Models.MenuItem>
            {
                new()
                {
                    Id = "5979224",
                    Article = "A1004292",
                    Name = "Каша гречневая",
                    Price = 50,
                    IsWeighted = false,
                    FullPath = "ПРОИЗВОДСТВО\\\\Гарниры",
                    Barcodes = new List<string> { "57890975627974236429" }
                }
            };

            return Task.FromResult<IReadOnlyList<SmartMealClient.Models.MenuItem>>(items);
        }

        public Task SendOrderAsync(SmartMealClient.Models.Order order)
        {
            // ничего не делаем, просто считаем, что заказ отправлен
            return Task.CompletedTask;
        }
    }
}
