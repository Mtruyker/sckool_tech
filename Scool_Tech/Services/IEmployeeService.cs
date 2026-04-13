using Scool_Tech.Models;

namespace Scool_Tech.Services;

public interface IEmployeeService
{
    Task<List<Employee>> GetAllAsync(string? search);
    Task<(bool Success, string Error)> SaveAsync(Employee employee);
    Task<(bool Success, string Error)> DeleteAsync(Employee? employee);
}
