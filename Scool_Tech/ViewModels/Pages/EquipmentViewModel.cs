using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Scool_Tech.Models;
using Scool_Tech.Services;

namespace Scool_Tech.ViewModels.Pages;

public partial class EquipmentViewModel(
    IEquipmentService equipmentService,
    ILookupService lookupService,
    IDialogService dialogService,
    IAuthenticationService authenticationService) : ViewModelBase
{
    public ObservableCollection<Equipment> Items { get; } = [];
    public ObservableCollection<Classroom> Classrooms { get; } = [];
    public ObservableCollection<EquipmentStatus> Statuses { get; } = [];

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private Classroom? _selectedClassroom;

    [ObservableProperty]
    private EquipmentStatus? _selectedStatus;

    [ObservableProperty]
    private Equipment? _selectedItem;

    public bool IsAdmin => authenticationService.CurrentUser?.IsAdmin == true;

    public async Task InitializeAsync()
    {
        await LoadLookupsAsync();
        await RefreshAsync();
    }

    [RelayCommand]
    private async Task RefreshAsync()
    {
        Items.Clear();
        var data = await equipmentService.GetAllAsync(SearchText, SelectedClassroom?.Id, SelectedStatus?.Id);
        foreach (var item in data)
        {
            Items.Add(item);
        }
    }

    [RelayCommand]
    private async Task ClearFiltersAsync()
    {
        SearchText = string.Empty;
        SelectedClassroom = null;
        SelectedStatus = null;
        await RefreshAsync();
    }

    [RelayCommand]
    private async Task AddAsync()
    {
        if (!IsAdmin)
        {
            return;
        }

        var equipment = new Equipment { ReceiptDate = DateOnly.FromDateTime(DateTime.Today) };
        var saved = await dialogService.ShowEquipmentEditorAsync(equipment, "Добавление оборудования");
        if (saved)
        {
            await LoadLookupsAsync();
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

        var equipment = new Equipment
        {
            Id = SelectedItem.Id,
            Name = SelectedItem.Name,
            InventoryNumber = SelectedItem.InventoryNumber,
            CategoryId = SelectedItem.CategoryId,
            StatusId = SelectedItem.StatusId,
            ClassroomId = SelectedItem.ClassroomId,
            ResponsibleEmployeeId = SelectedItem.ResponsibleEmployeeId,
            ReceiptDate = SelectedItem.ReceiptDate,
            Cost = SelectedItem.Cost,
            Notes = SelectedItem.Notes,
            CreatedAt = SelectedItem.CreatedAt
        };

        var saved = await dialogService.ShowEquipmentEditorAsync(equipment, "Редактирование оборудования");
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

        var confirmed = await dialogService.ShowConfirmationAsync("Удаление оборудования", $"Удалить оборудование {SelectedItem.Name}?");
        if (!confirmed)
        {
            return;
        }

        var result = await equipmentService.DeleteAsync(SelectedItem);
        if (!result.Success)
        {
            await dialogService.ShowMessageAsync("Ошибка", result.Error);
            return;
        }

        await RefreshAsync();
    }

    private async Task LoadLookupsAsync()
    {
        Classrooms.Clear();
        foreach (var classroom in await lookupService.GetClassroomsAsync())
        {
            Classrooms.Add(classroom);
        }

        Statuses.Clear();
        foreach (var status in await lookupService.GetEquipmentStatusesAsync())
        {
            Statuses.Add(status);
        }
    }
}
