using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Scool_Tech.Helpers;
using Scool_Tech.Models;
using Scool_Tech.Services;

namespace Scool_Tech.ViewModels.Dialogs;

public partial class BookingEditorViewModel(IBookingService bookingService, ILookupService lookupService) : DialogViewModelBase
{
    private Booking _booking = new();

    public ObservableCollection<Classroom> Classrooms { get; } = [];

    [ObservableProperty]
    private string _title = string.Empty;

    [ObservableProperty]
    private string _bookingTitle = string.Empty;

    [ObservableProperty]
    private string _purpose = string.Empty;

    [ObservableProperty]
    private Classroom? _selectedClassroom;

    [ObservableProperty]
    private DateTimeOffset? _selectedDate = DateTimeOffset.Now;

    [ObservableProperty]
    private TimeSpan? _startTime = new(8, 0, 0);

    [ObservableProperty]
    private TimeSpan? _endTime = new(8, 45, 0);

    [ObservableProperty]
    private int _attendeeCount = 1;

    [ObservableProperty]
    private string _status = "Активно";

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    public async Task ConfigureAsync(Booking booking, string title)
    {
        _booking = booking;
        Title = title;
        BookingTitle = booking.Title;
        Purpose = booking.Purpose;
        var localStartAt = booking.StartAt == default ? DateTime.Now : DateTimeHelper.ToLocal(booking.StartAt);
        var localEndAt = booking.EndAt == default ? DateTime.Now.AddMinutes(45) : DateTimeHelper.ToLocal(booking.EndAt);
        SelectedDate = booking.StartAt == default ? DateTimeOffset.Now : DateTimeHelper.ToLocalOffset(booking.StartAt);
        StartTime = booking.StartAt == default ? new TimeSpan(8, 0, 0) : localStartAt.TimeOfDay;
        EndTime = booking.EndAt == default ? new TimeSpan(8, 45, 0) : localEndAt.TimeOfDay;
        AttendeeCount = booking.AttendeeCount == 0 ? 1 : booking.AttendeeCount;
        Status = string.IsNullOrWhiteSpace(booking.Status) ? "Активно" : booking.Status;

        Classrooms.Clear();
        foreach (var classroom in await lookupService.GetClassroomsAsync())
        {
            Classrooms.Add(classroom);
        }

        SelectedClassroom = Classrooms.FirstOrDefault(x => x.Id == booking.ClassroomId);
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        _booking.Title = BookingTitle;
        _booking.Purpose = Purpose;
        _booking.ClassroomId = SelectedClassroom?.Id ?? 0;
        _booking.StartAt = DateTimeHelper.CombineLocalDateAndTimeToUtc(SelectedDate, StartTime);
        _booking.EndAt = DateTimeHelper.CombineLocalDateAndTimeToUtc(SelectedDate, EndTime);
        _booking.AttendeeCount = AttendeeCount;
        _booking.Status = Status;

        var result = await bookingService.SaveAsync(_booking);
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
