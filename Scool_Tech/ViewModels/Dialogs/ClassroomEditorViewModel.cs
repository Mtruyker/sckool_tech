using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Scool_Tech.Models;
using Scool_Tech.Services;

namespace Scool_Tech.ViewModels.Dialogs;

public partial class ClassroomEditorViewModel(IClassroomService classroomService, ILookupService lookupService) : DialogViewModelBase
{
    private Classroom _classroom = new();

    public ObservableCollection<Employee> Employees { get; } = [];

    [ObservableProperty]
    private string _title = string.Empty;

    [ObservableProperty]
    private string _roomNumber = string.Empty;

    [ObservableProperty]
    private string _name = string.Empty;

    [ObservableProperty]
    private string _roomType = string.Empty;

    [ObservableProperty]
    private int _capacity = 1;

    [ObservableProperty]
    private Employee? _selectedEmployee;

    [ObservableProperty]
    private bool _isAvailable = true;

    [ObservableProperty]
    private string? _notes;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    public async Task ConfigureAsync(Classroom classroom, string title)
    {
        _classroom = classroom;
        Title = title;
        RoomNumber = classroom.RoomNumber;
        Name = classroom.Name;
        RoomType = classroom.RoomType;
        Capacity = classroom.Capacity == 0 ? 1 : classroom.Capacity;
        IsAvailable = classroom.IsAvailable;
        Notes = classroom.Notes;

        Employees.Clear();
        var employees = await lookupService.GetEmployeesAsync();
        foreach (var employee in employees)
        {
            Employees.Add(employee);
        }

        SelectedEmployee = Employees.FirstOrDefault(x => x.Id == classroom.ResponsibleEmployeeId);
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        _classroom.RoomNumber = RoomNumber;
        _classroom.Name = Name;
        _classroom.RoomType = RoomType;
        _classroom.Capacity = Capacity;
        _classroom.ResponsibleEmployeeId = SelectedEmployee?.Id;
        _classroom.IsAvailable = IsAvailable;
        _classroom.Notes = Notes;

        var result = await classroomService.SaveAsync(_classroom);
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
