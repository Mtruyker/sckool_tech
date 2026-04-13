using Scool_Tech.Models;

namespace Scool_Tech.Services;

public interface IEquipmentService
{
    Task<List<Equipment>> GetAllAsync(string? search, int? classroomId, int? statusId);
    Task<(bool Success, string Error)> SaveAsync(Equipment equipment);
    Task<(bool Success, string Error)> DeleteAsync(Equipment? equipment);
}
