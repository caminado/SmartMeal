using SmartMealClient.Options;
using SmartMealClient.Services;
using Sms.Test;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddOptions<SmartMealOptions>()
    .Bind(builder.Configuration.GetSection(SmartMealOptions.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddSingleton<ISmartMealApiClient>(sp =>
{
    var config = sp.GetRequiredService<IConfiguration>();
    var grpcEndpoint = config["SmartMeal:GrpcEndpoint"] ?? "https://localhost:5001";
    return new SmartMealGrpcClient(grpcEndpoint);
});


var app = builder.Build();

app.MapGet("/menu", async (ISmartMealApiClient client) =>
{
    var menu = await client.GetMenuAsync();
    return Results.Ok(menu);
});

app.MapPost("/orders", async (ISmartMealApiClient client, Order order) =>
{
    await client.SendOrderAsync(order);
    return Results.Accepted();
});

app.Run();

public partial class Program;
