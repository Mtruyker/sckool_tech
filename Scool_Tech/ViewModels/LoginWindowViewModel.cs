using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Scool_Tech.Services;

namespace Scool_Tech.ViewModels;

public partial class LoginWindowViewModel(IAuthenticationService authenticationService) : ViewModelBase
{
    public event Func<Task>? LoginSucceeded;

    [ObservableProperty]
    private string _username = "admin";

    [ObservableProperty]
    private string _password = "Admin123!";

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    [ObservableProperty]
    private bool _isBusy;

    [RelayCommand]
    private async Task LoginAsync()
    {
        if (IsBusy)
        {
            return;
        }

        ErrorMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "Введите логин и пароль.";
            return;
        }

        IsBusy = true;
        try
        {
            var user = await authenticationService.LoginAsync(Username, Password);
            if (user is null)
            {
                ErrorMessage = "Неверный логин или пароль.";
                return;
            }

            if (LoginSucceeded is not null)
            {
                await LoginSucceeded.Invoke();
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Ошибка авторизации: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
