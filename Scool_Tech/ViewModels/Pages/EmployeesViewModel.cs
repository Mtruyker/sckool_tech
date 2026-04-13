using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Scool_Tech.Models;
using Scool_Tech.Services;

namespace Scool_Tech.ViewModels.Pages;

public partial class EmployeesViewModel(
    IEmployeeService employeeService,
    IDialogService dialogService,
    IAuthenticationService authenticationService) : ViewModelBase
{
    public ObservableCollection<Employee> Items { get; } = [];

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private Employee? _selectedItem;

    public bool IsAdmin => authenticationService.CurrentUser?.IsAdmin == true;

    public async Task InitializeAsync()
    {
        await RefreshAsync();
    }

    [RelayCommand]
    private async Task RefreshAsync()
    {
        Items.Clear();
        foreach (var employee in await employeeService.GetAllAsync(SearchText))
        {
            Items.Add(employee);
        }
    }

    [RelayCommand]
    private async Task ClearFiltersAsync()
    {
        SearchText = string.Empty;
        await RefreshAsync();
    }

    [RelayCommand]
    private async Task AddAsync()
    {
        if (!IsAdmin)
        {
            return;
        }

        var employee = new Employee { IsActive = true };
        var saved = await dialogService.ShowEmployeeEditorAsync(employee, "Добавление сотрудника");
        if (saved)
        {
            await RefreshAsync();
        }
    }

    [RelayCommand]
    private async Task EditAsync()
    {
        if (!IsAdmin || SelectedItem is null)
        {
            return;
        }

        var employee = new Employee
        {
            Id = SelectedItem.Id,
            LastName = SelectedItem.LastName,
            FirstName = SelectedItem.FirstName,
            MiddleName = SelectedItem.MiddleName,
            Position = SelectedItem.Position,
            Phone = SelectedItem.Phone,
            Email = SelectedItem.Email,
            IsActive = SelectedItem.IsActive,
            CreatedAt = SelectedItem.CreatedAt
        };

        var saved = await dialogService.ShowEmployeeEditorAsync(employee, "Редактирование сотрудника");
        if (saved)
        {
            await RefreshAsync();
        }
    }

    [RelayCommand]
    private async Task DeleteAsync()
    {
        if (!IsAdmin || SelectedItem is null)
        {
            return;
        }

        var confirmed = await dialogService.ShowConfirmationAsync("Удаление сотрудника", $"Удалить сотрудника {SelectedItem.FullName}?");
        if (!confirmed)
        {
            return;
        }

        var result = await employeeService.DeleteAsync(SelectedItem);
        if (!result.Success)
        {
            await dialogService.ShowMessageAsync("Ошибка", result.Error);
            return;
        }

        await RefreshAsync();
    }
}
