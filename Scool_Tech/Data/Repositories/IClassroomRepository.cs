using Scool_Tech.Models;

namespace Scool_Tech.Data.Repositories;

public interface IClassroomRepository
{
    Task<List<Classroom>> GetAllAsync(string? search, string? roomType);
    Task<List<Classroom>> GetAvailableAsync(DateTime startAt, DateTime endAt);
    Task<Classroom?> GetByIdAsync(int id);
    Task<bool> ExistsByRoomNumberAsync(string roomNumber, int? excludeId = null);
    Task AddAsync(Classroom classroom);
    Task UpdateAsync(Classroom classroom);
    Task DeleteAsync(Classroom classroom);
}
