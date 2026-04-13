using Scool_Tech.Models;

namespace Scool_Tech.Services;

public interface IClassroomService
{
    Task<List<Classroom>> GetAllAsync(string? search, string? roomType);
    Task<List<Classroom>> GetAvailableAsync(DateTime startAt, DateTime endAt);
    Task<(bool Success, string Error)> SaveAsync(Classroom classroom);
    Task<(bool Success, string Error)> DeleteAsync(Classroom? classroom);
}
