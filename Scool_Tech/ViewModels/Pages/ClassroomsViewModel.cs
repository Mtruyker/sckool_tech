using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Scool_Tech.Models;
using Scool_Tech.Services;

namespace Scool_Tech.ViewModels.Pages;

public partial class ClassroomsViewModel(
    IClassroomService classroomService,
    ILookupService lookupService,
    IDialogService dialogService,
    IAuthenticationService authenticationService,
    IBookingService bookingService) : ViewModelBase
{
    public ObservableCollection<Classroom> Items { get; } = [];
    public ObservableCollection<string> RoomTypes { get; } = [];

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private string? _selectedRoomType;

    [ObservableProperty]
    private Classroom? _selectedItem;

    [ObservableProperty]
    private bool _isBusy;

    public bool IsAdmin => authenticationService.CurrentUser?.IsAdmin == true;

    public async Task InitializeAsync()
    {
        await LoadLookupsAsync();
        await RefreshAsync();
    }

    [RelayCommand]
    private async Task RefreshAsync()
    {
        IsBusy = true;
        try
        {
            Items.Clear();
            var classrooms = await classroomService.GetAllAsync(SearchText, SelectedRoomType);
            foreach (var classroom in classrooms)
            {
                Items.Add(classroom);
            }
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task ClearFiltersAsync()
    {
        SearchText = string.Empty;
        SelectedRoomType = null;
        await RefreshAsync();
    }

    [RelayCommand]
    private async Task AddAsync()
    {
        if (!IsAdmin)
        {
            return;
        }

        var saved = await dialogService.ShowClassroomEditorAsync(new Classroom { IsAvailable = true, Capacity = 1 }, "Добавление кабинета");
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

        var classroom = new Classroom
        {
            Id = SelectedItem.Id,
            RoomNumber = SelectedItem.RoomNumber,
            Name = SelectedItem.Name,
            RoomType = SelectedItem.RoomType,
            Capacity = SelectedItem.Capacity,
            ResponsibleEmployeeId = SelectedItem.ResponsibleEmployeeId,
            IsAvailable = SelectedItem.IsAvailable,
            Notes = SelectedItem.Notes,
            CreatedAt = SelectedItem.CreatedAt
        };

        var saved = await dialogService.ShowClassroomEditorAsync(classroom, "Редактирование кабинета");
        if (saved)
        {
            await LoadLookupsAsync();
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

        var confirmed = await dialogService.ShowConfirmationAsync("Удаление кабинета", $"Удалить кабинет {SelectedItem.DisplayName}?");
        if (!confirmed)
        {
            return;
        }

        var result = await classroomService.DeleteAsync(SelectedItem);
        if (!result.Success)
        {
            await dialogService.ShowMessageAsync("Ошибка", result.Error);
            return;
        }

        await RefreshAsync();
    }

    [RelayCommand]
    private async Task ViewScheduleAsync()
    {
        if (SelectedItem is null)
        {
            return;
        }

        var bookings = await bookingService.GetClassroomScheduleAsync(SelectedItem.Id);
        var text = bookings.Count == 0
            ? "Для выбранного кабинета нет активных бронирований."
            : string.Join(Environment.NewLine, bookings.Select(x => $"{x.LocalStartAt:dd.MM.yyyy HH:mm} - {x.LocalEndAt:HH:mm} | {x.Title} | {x.User?.Employee?.FullName}"));

        await dialogService.ShowMessageAsync($"Занятость кабинета {SelectedItem.RoomNumber}", text);
    }

    private async Task LoadLookupsAsync()
    {
        RoomTypes.Clear();
        var types = await lookupService.GetRoomTypesAsync();
        foreach (var type in types)
        {
            RoomTypes.Add(type);
        }
    }
}
