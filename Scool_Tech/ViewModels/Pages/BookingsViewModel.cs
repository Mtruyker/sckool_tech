using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Scool_Tech.Helpers;
using Scool_Tech.Models;
using Scool_Tech.Services;

namespace Scool_Tech.ViewModels.Pages;

public partial class BookingsViewModel(
    IBookingService bookingService,
    ILookupService lookupService,
    IDialogService dialogService,
    IAuthenticationService authenticationService) : ViewModelBase
{
    public ObservableCollection<Booking> Items { get; } = [];
    public ObservableCollection<Classroom> Classrooms { get; } = [];
    public ObservableCollection<Classroom> AvailableClassrooms { get; } = [];

    [ObservableProperty]
    private Classroom? _selectedClassroom;

    [ObservableProperty]
    private DateTimeOffset? _selectedDate = DateTimeOffset.Now;

    [ObservableProperty]
    private Booking? _selectedItem;

    [ObservableProperty]
    private DateTimeOffset? _availabilityDate = DateTimeOffset.Now;

    [ObservableProperty]
    private TimeSpan? _availabilityStart = new(8, 0, 0);

    [ObservableProperty]
    private TimeSpan? _availabilityEnd = new(8, 45, 0);

    public bool IsAdmin => authenticationService.CurrentUser?.IsAdmin == true;

    public async Task InitializeAsync()
    {
        await LoadLookupsAsync();
        await RefreshAsync();
        await SearchAvailabilityAsync();
    }

    [RelayCommand]
    private async Task RefreshAsync()
    {
        Items.Clear();
        DateTime? dayStartUtc = null;
        DateTime? dayEndUtc = null;
        if (SelectedDate.HasValue)
        {
            (dayStartUtc, dayEndUtc) = DateTimeHelper.GetUtcDayBounds(SelectedDate.Value);
        }

        var items = await bookingService.GetAllAsync(SelectedClassroom?.Id, dayStartUtc, dayEndUtc);
        foreach (var item in items)
        {
            Items.Add(item);
        }
    }

    [RelayCommand]
    private async Task AddAsync()
    {
        var booking = new Booking
        {
            StartAt = DateTimeHelper.CombineLocalDateAndTimeToUtc(DateTimeOffset.Now, new TimeSpan(8, 0, 0)),
            EndAt = DateTimeHelper.CombineLocalDateAndTimeToUtc(DateTimeOffset.Now, new TimeSpan(8, 45, 0)),
            AttendeeCount = 1,
            Status = "Активно"
        };

        var saved = await dialogService.ShowBookingEditorAsync(booking, "Создание бронирования");
        if (saved)
        {
            await RefreshAsync();
            await SearchAvailabilityAsync();
        }
    }

    [RelayCommand]
    private async Task EditAsync()
    {
        if (SelectedItem is null)
        {
            return;
        }

        var booking = new Booking
        {
            Id = SelectedItem.Id,
            ClassroomId = SelectedItem.ClassroomId,
            UserId = SelectedItem.UserId,
            Title = SelectedItem.Title,
            Purpose = SelectedItem.Purpose,
            StartAt = SelectedItem.StartAt,
            EndAt = SelectedItem.EndAt,
            AttendeeCount = SelectedItem.AttendeeCount,
            Status = SelectedItem.Status,
            CreatedAt = SelectedItem.CreatedAt
        };

        var saved = await dialogService.ShowBookingEditorAsync(booking, "Редактирование бронирования");
        if (saved)
        {
            await RefreshAsync();
            await SearchAvailabilityAsync();
        }
    }

    [RelayCommand]
    private async Task DeleteAsync()
    {
        if (SelectedItem is null)
        {
            return;
        }

        var confirmed = await dialogService.ShowConfirmationAsync("Удаление бронирования", $"Удалить бронирование \"{SelectedItem.Title}\"?");
        if (!confirmed)
        {
            return;
        }

        var result = await bookingService.DeleteAsync(SelectedItem);
        if (!result.Success)
        {
            await dialogService.ShowMessageAsync("Ошибка", result.Error);
            return;
        }

        await RefreshAsync();
        await SearchAvailabilityAsync();
    }

    [RelayCommand]
    private async Task SearchAvailabilityAsync()
    {
        AvailableClassrooms.Clear();

        var startAt = DateTimeHelper.CombineLocalDateAndTimeToUtc(AvailabilityDate, AvailabilityStart);
        var endAt = DateTimeHelper.CombineLocalDateAndTimeToUtc(AvailabilityDate, AvailabilityEnd);
        if (endAt <= startAt)
        {
            return;
        }

        var classrooms = await bookingService.FindAvailableClassroomsAsync(startAt, endAt);
        foreach (var classroom in classrooms)
        {
            AvailableClassrooms.Add(classroom);
        }
    }

    private async Task LoadLookupsAsync()
    {
        Classrooms.Clear();
        foreach (var classroom in await lookupService.GetClassroomsAsync())
        {
            Classrooms.Add(classroom);
        }
    }
}
