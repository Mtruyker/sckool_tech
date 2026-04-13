using Scool_Tech.Models;

namespace Scool_Tech.Services;

public interface IBookingService
{
    Task<List<Booking>> GetAllAsync(int? classroomId, DateTime? dayStartUtc, DateTime? dayEndUtc);
    Task<List<Booking>> GetClassroomScheduleAsync(int classroomId);
    Task<List<Classroom>> FindAvailableClassroomsAsync(DateTime startAt, DateTime endAt);
    Task<(bool Success, string Error)> SaveAsync(Booking booking);
    Task<(bool Success, string Error)> DeleteAsync(Booking? booking);
}
