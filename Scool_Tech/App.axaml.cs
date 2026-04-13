using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core;
using Avalonia.Data.Core.Plugins;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using Scool_Tech.Infrastructure;
using Scool_Tech.ViewModels;
using Scool_Tech.Views.Dialogs;
using Scool_Tech.Views;
using System;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace Scool_Tech;

public partial class App : Application
{
    private IServiceProvider? _serviceProvider;
    private IServiceScope? _mainScope;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            DisableAvaloniaDataAnnotationValidation();
            _serviceProvider = ServiceRegistration.Build();
            ShowLogin(desktop);
            _ = InitializeDatabaseAsync();
        }

        base.OnFrameworkInitializationCompleted();
    }

    private void DisableAvaloniaDataAnnotationValidation()
    {
        // Get an array of plugins to remove
        var dataValidationPluginsToRemove =
            BindingPlugins.DataValidators.OfType<DataAnnotationsValidationPlugin>().ToArray();

        // remove each entry found
        foreach (var plugin in dataValidationPluginsToRemove)
        {
            BindingPlugins.DataValidators.Remove(plugin);
        }
    }

    private void ShowLogin(IClassicDesktopStyleApplicationLifetime desktop)
    {
        var loginScope = _serviceProvider!.CreateScope();
        var loginWindow = new LoginWindow();
        var loginViewModel = loginScope.ServiceProvider.GetRequiredService<LoginWindowViewModel>();
        loginWindow.DataContext = loginViewModel;
        desktop.MainWindow = loginWindow;

        loginViewModel.LoginSucceeded += async () =>
        {
            loginScope.Dispose();
            await ShowMainWindowAsync(desktop, loginWindow);
        };

        loginWindow.Show();
    }

    private async Task ShowMainWindowAsync(IClassicDesktopStyleApplicationLifetime desktop, LoginWindow loginWindow)
    {
        _mainScope?.Dispose();
        _mainScope = _serviceProvider!.CreateScope();
        var mainWindow = new MainWindow();
        var mainViewModel = _mainScope.ServiceProvider.GetRequiredService<MainWindowViewModel>();
        mainWindow.DataContext = mainViewModel;
        desktop.MainWindow = mainWindow;

        mainViewModel.LogoutRequested += async () =>
        {
            mainWindow.Close();
            _mainScope?.Dispose();
            _mainScope = null;
            ShowLogin(desktop);
            await Task.CompletedTask;
        };

        mainWindow.Show();
        loginWindow.Close();

        try
        {
            await Task.Yield();
            await mainViewModel.InitializeCommand.ExecuteAsync(null);
        }
        catch (Exception ex)
        {
            var messageWindow = new MessageDialogWindow("Ошибка загрузки", ex.Message);
            await messageWindow.ShowDialog(mainWindow);
        }
    }

    private async Task InitializeDatabaseAsync()
    {
        try
        {
            using var scope = _serviceProvider!.CreateScope();
            await DatabaseInitializer.InitializeAsync(scope.ServiceProvider);
        }
        catch (Exception ex)
        {
            Trace.TraceWarning($"Database initialization skipped: {ex.Message}");
        }
    }
}
