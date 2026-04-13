using Scool_Tech.Models;

namespace Scool_Tech.Data.Repositories;

public interface IEquipmentRepository
{
    Task<List<Equipment>> GetAllAsync(string? search, int? classroomId, int? statusId);
    Task<Equipment?> GetByIdAsync(int id);
    Task<bool> ExistsByInventoryNumberAsync(string inventoryNumber, int? excludeId = null);
    Task AddAsync(Equipment equipment);
    Task UpdateAsync(Equipment equipment);
    Task DeleteAsync(Equipment equipment);
}
