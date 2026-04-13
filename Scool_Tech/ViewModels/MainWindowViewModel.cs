using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Scool_Tech.Infrastructure;
using Scool_Tech.Services;
using Scool_Tech.ViewModels.Pages;

namespace Scool_Tech.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly IAuthenticationService _authenticationService;

    public MainWindowViewModel(
        AppEnvironment environment,
        IAuthenticationService authenticationService,
        ClassroomsViewModel classroomsViewModel,
        EquipmentViewModel equipmentViewModel,
        BookingsViewModel bookingsViewModel,
        EmployeesViewModel employeesViewModel)
    {
        _authenticationService = authenticationService;
        SchoolName = environment.SchoolName;
        ClassroomsViewModel = classroomsViewModel;
        EquipmentViewModel = equipmentViewModel;
        BookingsViewModel = bookingsViewModel;
        EmployeesViewModel = employeesViewModel;
    }

    public event Func<Task>? LogoutRequested;

    [ObservableProperty]
    private bool _isInitializing;

    public string SchoolName { get; }
    public string CurrentUserName => _authenticationService.CurrentUser?.FullName ?? "Не авторизован";
    public string CurrentRole => _authenticationService.CurrentUser?.RoleName ?? string.Empty;
    public bool IsAdmin => _authenticationService.CurrentUser?.IsAdmin == true;

    public ClassroomsViewModel ClassroomsViewModel { get; }
    public EquipmentViewModel EquipmentViewModel { get; }
    public BookingsViewModel BookingsViewModel { get; }
    public EmployeesViewModel EmployeesViewModel { get; }

    [RelayCommand]
    private async Task InitializeAsync()
    {
        if (IsInitializing)
        {
            return;
        }

        IsInitializing = true;
        try
        {
            await ClassroomsViewModel.InitializeAsync();
            await Task.Yield();
            await EquipmentViewModel.InitializeAsync();
            await Task.Yield();
            await BookingsViewModel.InitializeAsync();
            await Task.Yield();
            await EmployeesViewModel.InitializeAsync();
            OnPropertyChanged(nameof(CurrentUserName));
            OnPropertyChanged(nameof(CurrentRole));
            OnPropertyChanged(nameof(IsAdmin));
        }
        finally
        {
            IsInitializing = false;
        }
    }

    [RelayCommand]
    private async Task LogoutAsync()
    {
        _authenticationService.Logout();
        if (LogoutRequested is not null)
        {
            await LogoutRequested.Invoke();
        }
    }
}
