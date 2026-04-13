using Scool_Tech.Models;

namespace Scool_Tech.Services;

public interface ILookupService
{
    Task<List<Employee>> GetEmployeesAsync();
    Task<List<Classroom>> GetClassroomsAsync();
    Task<List<EquipmentCategory>> GetEquipmentCategoriesAsync();
    Task<List<EquipmentStatus>> GetEquipmentStatusesAsync();
    Task<List<string>> GetRoomTypesAsync();
}
