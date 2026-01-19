using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;
using SmartMealWpfApp.Services;
using SmartMealWpfApp.ViewModels;
using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows;

namespace SmartMealWpfApp.Views;

public partial class MainWindow : Window
{
    private readonly IHost _host;

    public MainWindow()
    {
        InitializeComponent();

        _host = CreateHost();
        Loaded += async (s, e) => await InitializeAsync();
    }

    private IHost CreateHost()
    {
        var logFile = $"logs/test-sms-wpf-app-{DateTime.Now:yyyyMMdd}.log";
        Directory.CreateDirectory(Path.GetDirectoryName(logFile)!);

        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .WriteTo.Console()
            .WriteTo.File(logFile, rollingInterval: RollingInterval.Day)
            .CreateLogger();

        return Host.CreateDefaultBuilder()
            .UseSerilog()
            .ConfigureServices((context, services) =>
            {
                services.AddSingleton<EnvironmentService>();
                services.AddSingleton<MainViewModel>();
            })
            .Build();
    }

    private async Task InitializeAsync()
    {
        using var scope = _host.Services.CreateScope();
        var vm = scope.ServiceProvider.GetRequiredService<MainViewModel>();
        DataContext = vm;

        await vm.LoadAsync();
    }

    protected override void OnClosed(EventArgs e)
    {
        _host.Dispose();
        Log.CloseAndFlush();
        base.OnClosed(e);
    }
}
