using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Scool_Tech.Models;
using Scool_Tech.Services;

namespace Scool_Tech.ViewModels.Dialogs;

public partial class EquipmentEditorViewModel(IEquipmentService equipmentService, ILookupService lookupService) : DialogViewModelBase
{
    private Equipment _equipment = new();

    public ObservableCollection<EquipmentCategory> Categories { get; } = [];
    public ObservableCollection<EquipmentStatus> Statuses { get; } = [];
    public ObservableCollection<Classroom> Classrooms { get; } = [];
    public ObservableCollection<Employee> Employees { get; } = [];

    [ObservableProperty]
    private string _title = string.Empty;

    [ObservableProperty]
    private string _name = string.Empty;

    [ObservableProperty]
    private string _inventoryNumber = string.Empty;

    [ObservableProperty]
    private EquipmentCategory? _selectedCategory;

    [ObservableProperty]
    private EquipmentStatus? _selectedStatus;

    [ObservableProperty]
    private Classroom? _selectedClassroom;

    [ObservableProperty]
    private Employee? _selectedEmployee;

    [ObservableProperty]
    private DateTimeOffset? _receiptDate = DateTimeOffset.Now;

    [ObservableProperty]
    private decimal? _cost;

    [ObservableProperty]
    private string? _notes;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    public async Task ConfigureAsync(Equipment equipment, string title)
    {
        _equipment = equipment;
        Title = title;
        Name = equipment.Name;
        InventoryNumber = equipment.InventoryNumber;
        ReceiptDate = equipment.ReceiptDate == default ? DateTimeOffset.Now : equipment.ReceiptDate.ToDateTime(TimeOnly.MinValue);
        Cost = equipment.Cost;
        Notes = equipment.Notes;

        await LoadLookupsAsync();

        SelectedCategory = Categories.FirstOrDefault(x => x.Id == equipment.CategoryId);
        SelectedStatus = Statuses.FirstOrDefault(x => x.Id == equipment.StatusId);
        SelectedClassroom = Classrooms.FirstOrDefault(x => x.Id == equipment.ClassroomId);
        SelectedEmployee = Employees.FirstOrDefault(x => x.Id == equipment.ResponsibleEmployeeId);
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        _equipment.Name = Name;
        _equipment.InventoryNumber = InventoryNumber;
        _equipment.CategoryId = SelectedCategory?.Id ?? 0;
        _equipment.StatusId = SelectedStatus?.Id ?? 0;
        _equipment.ClassroomId = SelectedClassroom?.Id;
        _equipment.ResponsibleEmployeeId = SelectedEmployee?.Id;
        _equipment.ReceiptDate = DateOnly.FromDateTime((ReceiptDate ?? DateTimeOffset.Now).DateTime);
        _equipment.Cost = Cost;
        _equipment.Notes = Notes;

        var result = await equipmentService.SaveAsync(_equipment);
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

    private async Task LoadLookupsAsync()
    {
        Categories.Clear();
        foreach (var category in await lookupService.GetEquipmentCategoriesAsync())
        {
            Categories.Add(category);
        }

        Statuses.Clear();
        foreach (var status in await lookupService.GetEquipmentStatusesAsync())
        {
            Statuses.Add(status);
        }

        Classrooms.Clear();
        foreach (var classroom in await lookupService.GetClassroomsAsync())
        {
            Classrooms.Add(classroom);
        }

        Employees.Clear();
        foreach (var employee in await lookupService.GetEmployeesAsync())
        {
            Employees.Add(employee);
        }
    }
}
