using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Scool_Tech.Models;
using Scool_Tech.Services;

namespace Scool_Tech.ViewModels.Dialogs;

public partial class EmployeeEditorViewModel(IEmployeeService employeeService) : DialogViewModelBase
{
    private Employee _employee = new();

    [ObservableProperty]
    private string _title = string.Empty;

    [ObservableProperty]
    private string _lastName = string.Empty;

    [ObservableProperty]
    private string _firstName = string.Empty;

    [ObservableProperty]
    private string? _middleName;

    [ObservableProperty]
    private string _position = string.Empty;

    [ObservableProperty]
    private string? _phone;

    [ObservableProperty]
    private string? _email;

    [ObservableProperty]
    private bool _isActive = true;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    public Task ConfigureAsync(Employee employee, string title)
    {
        _employee = employee;
        Title = title;
        LastName = employee.LastName;
        FirstName = employee.FirstName;
        MiddleName = employee.MiddleName;
        Position = employee.Position;
        Phone = employee.Phone;
        Email = employee.Email;
        IsActive = employee.IsActive;
        return Task.CompletedTask;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        _employee.LastName = LastName;
        _employee.FirstName = FirstName;
        _employee.MiddleName = MiddleName;
        _employee.Position = Position;
        _employee.Phone = Phone;
        _employee.Email = Email;
        _employee.IsActive = IsActive;

        var result = await employeeService.SaveAsync(_employee);
        if (!result.Success)
        {
            ErrorMessage = result.Error;
            return;
        }

        Close(true);
    }

    [RelayCommand]
    private void Cancel()
    {
        Close(false);
    }
}
