using Scool_Tech.Models;

namespace Scool_Tech.Data.Repositories;

public interface IBookingRepository
{
    Task<List<Booking>> GetAllAsync(int? classroomId, DateTime? dayStartUtc, DateTime? dayEndUtc);
    Task<List<Booking>> GetByClassroomAsync(int classroomId);
    Task<Booking?> GetByIdAsync(int id);
    Task<bool> HasConflictAsync(int classroomId, DateTime startAt, DateTime endAt, int? excludeBookingId = null);
    Task AddAsync(Booking booking);
    Task UpdateAsync(Booking booking);
    Task DeleteAsync(Booking booking);
}
