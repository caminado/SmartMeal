using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace SmartMealWpfApp.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly Services.EnvironmentService _envService;
    private readonly ILogger<MainViewModel> _logger;

    [ObservableProperty]
    private ObservableCollection<Models.EnvironmentVariable> variables = new();

    [ObservableProperty]
    private bool isLoading;

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    public MainViewModel() { }
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.

    public MainViewModel(Services.EnvironmentService envService, ILogger<MainViewModel> logger)
    {
        _envService = envService;
        _logger = logger;
    }

    public async Task LoadAsync()
    {
        try
        {
            IsLoading = true;

            var config = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", optional: false)
                .AddJsonFile("appsettings.Development.json", optional: true)
                .AddEnvironmentVariables()
                .Build();

            var variableNames = config.GetSection("EnvironmentVariables").Get<string[]>() 
                ?? Array.Empty<string>();

            Variables.Clear();
            var loadedVars = _envService.LoadVariables(variableNames);
            foreach (var v in loadedVars)
            {
                Variables.Add(v);
            }

            _logger.LogInformation("Загружено {Count} переменных среды", Variables.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка загрузки переменных");
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private void Save()
    {
        try
        {
            _envService.SaveVariables(Variables);
            _logger.LogInformation("Сохранены переменные среды: {@Variables}", 
                Variables.Select(v => new { v.Name, v.Value }));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка сохранения переменных");
        }
    }
}
