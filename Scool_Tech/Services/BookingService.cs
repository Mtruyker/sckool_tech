using Scool_Tech.Data.Repositories;
using Scool_Tech.Helpers;
using Scool_Tech.Models;

namespace Scool_Tech.Services;

public class BookingService(IBookingRepository bookingRepository, IClassroomRepository classroomRepository, IAuthenticationService authenticationService) : IBookingService
{
    public Task<List<Booking>> GetAllAsync(int? classroomId, DateTime? dayStartUtc, DateTime? dayEndUtc) =>
        bookingRepository.GetAllAsync(classroomId, dayStartUtc, dayEndUtc);

    public Task<List<Booking>> GetClassroomScheduleAsync(int classroomId) => bookingRepository.GetByClassroomAsync(classroomId);

    public Task<List<Classroom>> FindAvailableClassroomsAsync(DateTime startAt, DateTime endAt) =>
        classroomRepository.GetAvailableAsync(DateTimeHelper.ToUtc(startAt), DateTimeHelper.ToUtc(endAt));

    public async Task<(bool Success, string Error)> SaveAsync(Booking booking)
    {
        booking.StartAt = DateTimeHelper.ToUtc(booking.StartAt);
        booking.EndAt = DateTimeHelper.ToUtc(booking.EndAt);
        booking.CreatedAt = booking.CreatedAt == default ? DateTime.UtcNow : DateTimeHelper.ToUtc(booking.CreatedAt);

        if (booking.ClassroomId <= 0)
        {
            return (false, "Не выбран кабинет для бронирования.");
        }

        if (string.IsNullOrWhiteSpace(booking.Title))
        {
            return (false, "Укажите краткое название бронирования.");
        }

        if (string.IsNullOrWhiteSpace(booking.Purpose))
        {
            return (false, "Укажите цель использования кабинета.");
        }

        if (booking.AttendeeCount <= 0)
        {
            return (false, "Количество участников должно быть больше нуля.");
        }

        if (booking.EndAt <= booking.StartAt)
        {
            return (false, "Время окончания должно быть больше времени начала.");
        }

        if (await bookingRepository.HasConflictAsync(booking.ClassroomId, booking.StartAt, booking.EndAt, booking.Id == 0 ? null : booking.Id))
        {
            return (false, "Выбранный кабинет уже занят в указанный промежуток времени.");
        }

        if (booking.UserId == 0)
        {
            booking.UserId = authenticationService.CurrentUser?.UserId ?? 0;
        }

        if (booking.UserId == 0)
        {
            return (false, "Не удалось определить текущего пользователя.");
        }

        booking.Title = booking.Title.Trim();
        booking.Purpose = booking.Purpose.Trim();
        booking.Status = string.IsNullOrWhiteSpace(booking.Status) ? "Активно" : booking.Status.Trim();

        if (booking.Id == 0)
        {
            await bookingRepository.AddAsync(booking);
        }
        else
        {
            await bookingRepository.UpdateAsync(booking);
        }

        return (true, string.Empty);
    }

    public async Task<(bool Success, string Error)> DeleteAsync(Booking? booking)
    {
        if (booking is null)
        {
            return (false, "Не выбрано бронирование для удаления.");
        }

        await bookingRepository.DeleteAsync(booking);
        return (true, string.Empty);
    }
}
