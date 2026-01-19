using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using SmartMealClient.Models;
using SmartMealClient.Options;
using System.Net.Http.Headers;
using System.Text;

namespace SmartMealClient.Services;

public class SmartMealApiClient : ISmartMealApiClient
{
    private readonly HttpClient _httpClient;
    private readonly SmartMealOptions _options;

    public SmartMealApiClient(
        HttpClient httpClient,
        IOptions<SmartMealOptions> options)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _options = options?.Value ?? throw new ArgumentNullException(nameof(options));

        if (string.IsNullOrWhiteSpace(_options.BaseUrl))
            throw new InvalidOperationException("SmartMeal:BaseUrl is not configured.");

        _httpClient.BaseAddress = new Uri(_options.BaseUrl);

        var authBytes = Encoding.ASCII.GetBytes($"{_options.Username}:{_options.Password}");
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Basic",
            Convert.ToBase64String(authBytes));

        if (!_httpClient.DefaultRequestHeaders.Accept.Contains(
                new MediaTypeWithQualityHeaderValue("application/json")))
        {
            _httpClient.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));
        }
    }

    public async Task<IReadOnlyList<MenuItem>> GetMenuAsync(bool withPrice = true)
    {
        var requestBody = new
        {
            Command = "GetMenu",
            CommandParameters = new
            {
                WithPrice = withPrice
            }
        };

        var json = JsonConvert.SerializeObject(requestBody);
        using var content = new StringContent(json, Encoding.UTF8, "application/json");

        using var response = await _httpClient.PostAsync(string.Empty, content)
            .ConfigureAwait(false);

        var responseString = await response.Content.ReadAsStringAsync()
            .ConfigureAwait(false);

        var envelope = JsonConvert.DeserializeObject<GetMenuResponseEnvelope>(responseString)
                       ?? throw new InvalidOperationException("Empty response or invalid JSON.");

        if (!envelope.Success)
        {
            throw new InvalidOperationException(
                $"Server returned error for GetMenu: {envelope.ErrorMessage}");
        }

        return envelope.Data?.MenuItems ?? new List<MenuItem>();
    }

    public async Task SendOrderAsync(Order order)
    {
        if (order == null) throw new ArgumentNullException(nameof(order));

        var commandParameters = new
        {
            OrderId = order.OrderId.ToString().ToUpperInvariant(),
            MenuItems = order.MenuItems
        };

        var requestBody = new
        {
            Command = "SendOrder",
            CommandParameters = commandParameters
        };

        var json = JsonConvert.SerializeObject(requestBody);
        using var content = new StringContent(json, Encoding.UTF8, "application/json");

        using var response = await _httpClient.PostAsync(string.Empty, content)
            .ConfigureAwait(false);

        var responseString = await response.Content.ReadAsStringAsync()
            .ConfigureAwait(false);

        var envelope = JsonConvert.DeserializeObject<SimpleResponseEnvelope>(responseString)
                       ?? throw new InvalidOperationException("Empty response or invalid JSON.");

        if (!envelope.Success)
        {
            throw new InvalidOperationException(
                $"Server returned error for SendOrder: {envelope.ErrorMessage}");
        }
    }

    #region Internal DTOs

    private class GetMenuResponseEnvelope
    {
        [JsonProperty("Command")]
        public string Command { get; set; } = string.Empty;

        [JsonProperty("Success")]
        public bool Success { get; set; }

        [JsonProperty("ErrorMessage")]
        public string ErrorMessage { get; set; } = string.Empty;

        [JsonProperty("Data")]
        public MenuData? Data { get; set; }
    }

    private class MenuData
    {
        [JsonProperty("MenuItems")]
        public List<MenuItem> MenuItems { get; set; } = new();
    }

    private class SimpleResponseEnvelope
    {
        [JsonProperty("Command")]
        public string Command { get; set; } = string.Empty;

        [JsonProperty("Success")]
        public bool Success { get; set; }

        [JsonProperty("ErrorMessage")]
        public string ErrorMessage { get; set; } = string.Empty;
    }

    #endregion
}
