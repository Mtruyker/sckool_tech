using Scool_Tech.Data.Repositories;
using Scool_Tech.Models;

namespace Scool_Tech.Services;

public class LookupService(ILookupRepository lookupRepository, IEmployeeRepository employeeRepository, IClassroomRepository classroomRepository) : ILookupService
{
    public Task<List<Employee>> GetEmployeesAsync() => employeeRepository.GetAllAsync(null);

    public Task<List<Classroom>> GetClassroomsAsync() => classroomRepository.GetAllAsync(null, null);

    public Task<List<EquipmentCategory>> GetEquipmentCategoriesAsync() => lookupRepository.GetEquipmentCategoriesAsync();

    public Task<List<EquipmentStatus>> GetEquipmentStatusesAsync() => lookupRepository.GetEquipmentStatusesAsync();

    public Task<List<string>> GetRoomTypesAsync() => lookupRepository.GetRoomTypesAsync();
}
