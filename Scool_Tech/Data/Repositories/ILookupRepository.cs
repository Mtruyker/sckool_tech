using Scool_Tech.Models;

namespace Scool_Tech.Data.Repositories;

public interface ILookupRepository
{
    Task<List<Role>> GetRolesAsync();
    Task<List<EquipmentCategory>> GetEquipmentCategoriesAsync();
    Task<List<EquipmentStatus>> GetEquipmentStatusesAsync();
    Task<List<string>> GetRoomTypesAsync();
}
